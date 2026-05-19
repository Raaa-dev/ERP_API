using CMG_Retail_ERP_Service.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using CMG_Retail_ERP_Service.Services;
using Microsoft.Extensions.Configuration;
using CMG_Retail_ERP_Service.Exceptions;
using System.Text.Json;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using static Microsoft.IO.RecyclableMemoryStreamManager;
using System.Data;
using System;
using static StackExchange.Redis.Role;
using System.Runtime.Intrinsics.X86;
using CMG_Retail_ERP_Service.Repositories.AuditLog.Dto;
using CMG_Retail_ERP_Service.Services.Redis;


public class CustomRetailErpContext : RetailErpContext
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IConfiguration _configuration;
    private readonly ISignalRService _signalRService;
    private readonly IRedisCacheService _cacheService;

    public CustomRetailErpContext(
            DbContextOptions<CustomRetailErpContext> options,
            ICurrentUserService currentUserService,
               IConfiguration configuration,
               ISignalRService signalRService,
               IRedisCacheService cacheService)
            : base(options)
    {
        _currentUserService = currentUserService;
        _configuration = configuration;
        _signalRService = signalRService;
        _cacheService = cacheService;

    }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            //optionsBuilder.UseNpgsql(connectionString);
            optionsBuilder.UseNpgsql(connectionString, o => o.EnableRetryOnFailure().UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
            .EnableSensitiveDataLogging();

            ///////////////////////////EnableRetryOnFailure////////////////////////////
            ///Enables automatic retry when PostgreSQL connection fails temporarily, such as:

            //network glitch

            //transient timeout

            //busy connection

            //deadlocks

            //failovers

            //EF Core will retry the query automatically.
            ///////////////////////////EnableRetryOnFailure////////////////////////////




            ////////////////////////////UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)
            //SplitQuery breaks it into multiple small queries, e.g.:

            //Query 1 → load ItemMaster

            //Query 2 → load Brand

            //Query 3 → load Barcodes

            //✔ Why it's good

            //Prevents heavy JOIN explosion

            //More stable under complex includes

            //Faster for large related datasets

            //Avoids EF running out of memory
            ////////////////////////////UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)
            ///

            ///////////////////////////.EnableSensitiveDataLogging()
            //WHERE "ItemCode" = @p0
            //    With it:
            //    WHERE "ItemCode" = 'DIV-001'

            //Easier debugging.
            //    Do NOT use in production if you have real customer data.
            ///////////////////////////.EnableSensitiveDataLogging()


        }
    }


    public override int SaveChanges()
    {
        // To maintain compatibility, we call the async version and block (DISCOURAGED, but functional):
        return SaveChangesAsync().GetAwaiter().GetResult();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // FIX: Call the new async version of the helper method.
        await SetCreatedTimestampsAsync();

        // ⭐️ NEW: Generate a unique GroupId for this entire transaction/Save operation ⭐️
        var transactionGroupId = Guid.NewGuid();

        var userId = _currentUserService.UserId ?? null; // get authenticated user as int
                                                         // This will hold the internal DB ID (int) if found.
        int? dbUserId = null;

        // 1. ASYNCHRONOUSLY look up the internal User ID (int) from the Employee ID (string)
        if (!string.IsNullOrEmpty(userId))
        {
            var userMaster = await Set<UserMaster>()
                .AsNoTracking()
                .Select(u => new { u.EmployeeId, u.Id }) // Only select what's needed for better performance
                .FirstOrDefaultAsync(u => u.EmployeeId == userId);

            dbUserId = userMaster?.Id; // Get the INT ID (e.g., 1 or 2)
        }


        var auditEntries = new List<AuditLog>();

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is AuditLog) continue; // don't audit the audit table itself

            if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
            {
                var tableName = entry.Metadata.GetTableName();
                var recordId = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue?.ToString();

                string? oldValues = null;
                string? newValues = null;

                if (entry.State == EntityState.Modified)
                {
                    var oldDict = entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.OriginalValue);
                    var newDict = entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue);

                    oldValues = JsonSerializer.Serialize(oldDict);
                    newValues = JsonSerializer.Serialize(newDict);
                }
                else if (entry.State == EntityState.Added)
                {
                    var newDict = entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue);
                    newValues = JsonSerializer.Serialize(newDict);
                }

                var dt = DateTime.UtcNow.AddHours(7);
                

                auditEntries.Add(new AuditLog
                {
                    UserId = dbUserId ?? null,
                    Action = entry.State == EntityState.Added ? "INSERT" : "UPDATE",
                    TableName = tableName ?? "",
                    RecordId = recordId,
                    OldValues = oldValues,
                    NewValues = newValues,
                    Timestamp = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified),
                    GroupId = transactionGroupId
                });


                // ⭐️START REAL TIME NOTIFICATION TO FRONTEND ⭐️
                // This executes ONLY if ExecuteInTransactionAsync completed without throwing an exception
                string updateMessage = $"Table '{tableName}' (ID: {recordId}) has been updated.";
                await _signalRService.BroadcastUpdateAsync(tableName ?? "",entry.State == EntityState.Added ? "INSERT" : "UPDATE", updateMessage);
                // ⭐️END REAL TIME NOTIFICATION TO FRONTEND ⭐️


                //const string ListCachePrefix = "audit_logs:list:*";
                //await _cacheService.DeleteByPrefixAsync(ListCachePrefix);

            }
        }

        // Save the original changes first
        var result = await base.SaveChangesAsync(cancellationToken);


        // Save audit logs directly to database
        if (auditEntries.Any())
        {
            await AuditLogs.AddRangeAsync(auditEntries, cancellationToken);
            await base.SaveChangesAsync(cancellationToken);

            Console.WriteLine(
                $"[AUDIT] Saved {auditEntries.Count} audit log(s) at {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        }


        return result;


        // 2. Execute the base SaveChangesAsync()
        //return await base.SaveChangesAsync(cancellationToken);


    }

    // FIX: Change method to be asynchronous.

    private async Task SetCreatedTimestampsAsync()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified); // Added Modified for completeness

        // Get the authenticated user's Employee ID (e.g., "90019217") from the token/service
        var employeeIdClaim = _currentUserService.UserId;

        // This will hold the internal DB ID (int) if found.
        int? dbUserId = null;

        // 1. ASYNCHRONOUSLY look up the internal User ID (int) from the Employee ID (string)
        if (!string.IsNullOrEmpty(employeeIdClaim))
        {
            var userMaster = await Set<UserMaster>()
                .AsNoTracking()
                .Select(u => new { u.EmployeeId, u.Id }) // Only select what's needed for better performance
                .FirstOrDefaultAsync(u => u.EmployeeId == employeeIdClaim);

            dbUserId = userMaster?.Id; // Get the INT ID (e.g., 1 or 2)
        }

        // 2. Iterate through all ADDED and MODIFIED entities
        foreach (var entry in entries)
        {
            // --- Common properties definition ---
            var createdByProp = entry.Properties
                .FirstOrDefault(p => p.Metadata.Name.Equals("CreatedByUserId", StringComparison.OrdinalIgnoreCase)); // Look for the mapped property name

            var updatedByProp = entry.Properties
                .FirstOrDefault(p => p.Metadata.Name.Equals("UpdatedByUserId", StringComparison.OrdinalIgnoreCase)); // Look for the mapped property name


            // --- Logic for Added Entities ---
            if (entry.State == EntityState.Added)
            {
                // Set CreatedAt (omitted for brevity, assume logic remains the same)
                var createdAtProp = entry.Properties
                    .FirstOrDefault(p => p.Metadata.Name.Equals("CreatedAt", StringComparison.OrdinalIgnoreCase));
                if (createdAtProp != null && createdAtProp.CurrentValue == null)
                {
                    var dt = DateTime.UtcNow.AddHours(7);
                    createdAtProp.CurrentValue = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);
                }

                if (createdByProp != null && createdByProp.CurrentValue == null)
                {
                    // FIX: Assign the nullable integer ID directly. 
                    // If dbUserId is null (user not found/unauthenticated), the property remains null (int4 NULL).
                    createdByProp.CurrentValue = dbUserId;
                }
            }

            // --- Logic for Modified Entities ---
            if (entry.State == EntityState.Modified)
            {
                // Set UpdatedAt (recommended)
                var updatedAtProp = entry.Properties
                    .FirstOrDefault(p => p.Metadata.Name.Equals("UpdatedAt", StringComparison.OrdinalIgnoreCase));
                if (updatedAtProp != null && updatedAtProp.CurrentValue == null)
                {
                    var dt = DateTime.UtcNow.AddHours(7);
                    updatedAtProp.CurrentValue = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);

                }

                // Set UpdatedBy (recommended)
                if (updatedByProp != null)
                {
                    // FIX: Assign the nullable integer ID directly for UpdatedBy.
                    updatedByProp.CurrentValue = dbUserId;
                }
            }
        }

    }



}
