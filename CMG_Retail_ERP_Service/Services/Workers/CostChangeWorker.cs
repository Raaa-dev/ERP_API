using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Services.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CMG_Retail_ERP_Service.Services.Workers
{
    public class CostChangeWorker : BackgroundService
    {
        private readonly ILogger<CostChangeWorker> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly WorkerSettings _settings;

        private int _runCount = 0;

        public CostChangeWorker(
            ILogger<CostChangeWorker> logger,
            IServiceScopeFactory scopeFactory,
            IOptions<WorkerSettings> settings)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _settings = settings.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine($"[START] CostChangeWorker started at {DateTime.Now}");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _runCount++;

                    Console.WriteLine($"[RUN #{_runCount}] CostChangeWorker triggered at {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

                    _logger.LogInformation(
                        "CostChangeWorker running #{RunCount} at {Time}",
                        _runCount,
                        DateTime.Now);

                    using var scope = _scopeFactory.CreateScope();

                    var context = scope.ServiceProvider.GetRequiredService<RetailErpContext>();

                    // ✅ LOG FOLDER
                    var logFolder = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "Logs",
                        "CostChangeLog");

                    // ✅ AUTO CREATE FOLDER
                    Directory.CreateDirectory(logFolder);

                    // ✅ DAILY LOG FILE
                    var logFilePath = Path.Combine(
                        logFolder,
                        $"CostChange_{DateTime.Now:yyyyMMdd}.txt");

                    // ✅ WRITE LOG METHOD
                    async Task WriteLog(string message)
                    {
                        var logMessage =
                            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";

                        await File.AppendAllTextAsync(logFilePath, logMessage);
                    }

                 
                    await WriteLog($"RUN #{_runCount} START");

                    var cambodiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

                    var cambodiaNow = TimeZoneInfo.ConvertTimeFromUtc(
                        DateTime.UtcNow,
                        cambodiaTimeZone);

                    var costChangesPermenent = await context.CostChangeHeaders
                        .Include(x => x.CostChangeDetails)
                        .Include(x => x.CostChangeStoreMaps)
                        .Where(x =>
                            x.TransactionType == "PERMANENT" &&
                            x.Status == "EFFECTED" &&
                            x.IsSync == false &&
                            x.StartDate <= cambodiaNow)
                        .ToListAsync();

                    await WriteLog($"FOUND {costChangesPermenent.Count} COST CHANGE(S)");

                    if (costChangesPermenent.Count > 0)
                    {
                        var itemIds = await context.CostChangeDetails
                            .Where(x =>
                                x.CostChange.TransactionType == "PERMANENT" &&
                                x.CostChange.Status == "EFFECTED" &&
                                x.CostChange.IsSync == false &&
                                x.CostChange.StartDate <= cambodiaNow)
                            .Select(x => x.ItemId)
                            .Distinct()
                            .ToListAsync();

                        var storeIds = costChangesPermenent
                            .SelectMany(x => x.CostChangeStoreMaps)
                            .Select(x => x.StoreId)
                            .Distinct()
                            .ToList();

                        var supplierContractIds = costChangesPermenent
                            .Select(x => x.SupplierContractId)
                            .Distinct()
                            .ToList();

                        var itemSuppliers = await context.ItemSupplierMaps
                            .Where(x => itemIds.Contains(x.ItemId))
                            .Where(x => supplierContractIds.Contains(x.SupplierContractId))
                            .Where(x => storeIds.Contains(x.StoreId))
                            .ToListAsync();

                        var newItemSupplierMaps = new List<ItemSupplierMap>();

                        foreach (var costChange in costChangesPermenent)
                        {
                            await WriteLog(
                                $"PROCESSING COST CHANGE ID: {costChange.Id} | CONTRACT: {costChange.SupplierContractId}");

                            foreach (var store in costChange.CostChangeStoreMaps)
                            {
                                foreach (var costChangeDetail in costChange.CostChangeDetails)
                                {
                                    var currentItemSupplier = itemSuppliers
                                        .Where(x => x.ItemId == costChangeDetail.ItemId)
                                        .Where(x => x.StoreId == store.StoreId)
                                        .Where(x => x.SupplierContractId == costChange.SupplierContractId)
                                        .Where(x => x.IsPrimary == true)
                                        .FirstOrDefault();

                                    // ✅ SET CURRENT PRIMARY TO FALSE
                                    if (currentItemSupplier != null)
                                    {
                                        currentItemSupplier.IsPrimary = false;

                                        await WriteLog(
                                            $"OLD PRIMARY SET FALSE | ITEM: {costChangeDetail.ItemId} | STORE: {store.StoreId}");
                                    }

                                    // ✅ ALWAYS CREATE NEW PRIMARY
                                    var newItemSupplierPrimary = new ItemSupplierMap
                                    {
                                        SupplierContractId = costChange.SupplierContractId,
                                        ItemId = costChangeDetail.ItemId,
                                        SupplierId = costChange.SupplierId,
                                        StoreId = store.StoreId,

                                        PurchaseTaxRatePercentage = currentItemSupplier?.PurchaseTaxRatePercentage ?? 0,
                                        PurchaseTaxId = currentItemSupplier?.PurchaseTaxId,

                                        UnitCostExclTax = costChangeDetail.NewCost,
                                        CreatedByUserId = costChange.CreatedByUserId,
                                        IsActive = true,

                                        // ✅ PRIMARY
                                        IsPrimary = true,

                                        // optional
                                        CreatedAt = DateTime.Now,
                                        
                                        CostChangeId = costChange.Id,
                                        CostChangeType = "PERMANENT"
                                    };

                                    newItemSupplierMaps.Add(newItemSupplierPrimary);

                                    await WriteLog(
                                        $"CREATED NEW PRIMARY | ITEM: {costChangeDetail.ItemId} | STORE: {store.StoreId} | COST: {costChangeDetail.NewCost}");
                                }
                            }

                            costChange.IsSync = true;


                            await WriteLog($"MARKED COST CHANGE {costChange.Id} AS SYNCED");
                        }

                        if (newItemSupplierMaps.Count > 0)
                        {
                            await context.ItemSupplierMaps.AddRangeAsync(newItemSupplierMaps);

                            await WriteLog(
                                $"ADD RANGE TOTAL NEW ITEM SUPPLIER: {newItemSupplierMaps.Count}");
                        }
                    }


              
                    // ===============================
                    // TEMPORARY COST CHANGE - APPLY
                    // ===============================
                    var costChangesTemporaryToApply = await context.CostChangeHeaders
                        .Include(x => x.CostChangeDetails)
                        .Include(x => x.CostChangeStoreMaps)
                        .Where(x =>
                            x.TransactionType == "TEMPORARY" &&
                            x.Status == "EFFECTED" &&
                            x.IsSync == false &&
                            x.StartDate <= cambodiaNow &&
                            x.EndDate >= cambodiaNow)
                        .ToListAsync();

                    await WriteLog($"FOUND {costChangesTemporaryToApply.Count} TEMPORARY COST CHANGE(S) TO APPLY");

                    foreach (var costChange in costChangesTemporaryToApply)
                    {
                        await WriteLog(
                            $"APPLY TEMPORARY COST CHANGE ID: {costChange.Id} | CONTRACT: {costChange.SupplierContractId}");

                        foreach (var store in costChange.CostChangeStoreMaps)
                        {
                            foreach (var detail in costChange.CostChangeDetails)
                            {
                                var currentPrimary = await context.ItemSupplierMaps
                                    .Where(x =>
                                        x.ItemId == detail.ItemId &&
                                        x.StoreId == store.StoreId &&
                                        x.SupplierContractId == costChange.SupplierContractId &&
                                        x.IsPrimary == true)
                                    .FirstOrDefaultAsync();

                                if (currentPrimary != null)
                                {
                                    currentPrimary.IsPrimary = false;

                                    await WriteLog(
                                        $"TEMP OLD PRIMARY SET FALSE | ITEM: {detail.ItemId} | STORE: {store.StoreId}");
                                }

                                var temporaryPrimary = new ItemSupplierMap
                                {
                                    SupplierContractId = costChange.SupplierContractId,
                                    ItemId = detail.ItemId,
                                    SupplierId = costChange.SupplierId,
                                    StoreId = store.StoreId,

                                    PurchaseTaxRatePercentage = currentPrimary?.PurchaseTaxRatePercentage ?? 0,
                                    PurchaseTaxId = currentPrimary?.PurchaseTaxId,

                                    UnitCostExclTax = detail.NewCost,
                                    CreatedByUserId = costChange.CreatedByUserId,
                                    IsActive = true,
                                    IsPrimary = true,
                                    CreatedAt = DateTime.Now,

                                    CostChangeId = costChange.Id,
                                    CostChangeType = "TEMPORARY",
                                };

                                await context.ItemSupplierMaps.AddAsync(temporaryPrimary);

                                await WriteLog(
                                    $"CREATED TEMPORARY PRIMARY | ITEM: {detail.ItemId} | STORE: {store.StoreId} | COST: {detail.NewCost}");
                            }
                        }

                        costChange.IsSync = true;

                        await WriteLog($"MARKED TEMPORARY COST CHANGE {costChange.Id} AS SYNCED");
                    }



                    // ===============================
                    // TEMPORARY COST CHANGE - EXPIRED RESET
                    // ===============================
                    var expiredTemporaryCostChanges = await context.CostChangeHeaders
                        .Include(x => x.CostChangeDetails)
                        .Include(x => x.CostChangeStoreMaps)
                        .Where(x =>
                            x.TransactionType == "TEMPORARY" &&
                            x.Status == "EFFECTED" &&
                            x.IsSync == true &&
                            x.EndDate < cambodiaNow)
                        .ToListAsync();

                    await WriteLog($"FOUND {expiredTemporaryCostChanges.Count} EXPIRED TEMPORARY COST CHANGE(S)");

                    foreach (var costChange in expiredTemporaryCostChanges)
                    {
                        await WriteLog(
                            $"RESET TEMPORARY COST CHANGE ID: {costChange.Id} | CONTRACT: {costChange.SupplierContractId}");

                        foreach (var store in costChange.CostChangeStoreMaps)
                        {
                            foreach (var detail in costChange.CostChangeDetails)
                            {
                                var temporaryPrimary = await context.ItemSupplierMaps
                                    .Where(x =>
                                        x.ItemId == detail.ItemId &&
                                        x.StoreId == store.StoreId &&
                                        x.SupplierContractId == costChange.SupplierContractId &&
                                        x.CostChangeId == costChange.Id &&
                                        x.CostChangeType == "TEMPORARY" &&
                                        x.IsPrimary == true)
                                    .FirstOrDefaultAsync();

                                if (temporaryPrimary != null)
                                {
                                    temporaryPrimary.IsPrimary = false;

                                    await WriteLog(
                                        $"TEMPORARY PRIMARY SET FALSE | ITEM: {detail.ItemId} | STORE: {store.StoreId}");

                                  
                                }

                                var latestPreviousPrimary = await context.ItemSupplierMaps
                                    .Where(x =>
                                        x.ItemId == detail.ItemId &&
                                        x.StoreId == store.StoreId &&
                                        x.SupplierContractId == costChange.SupplierContractId &&
                                        x.IsActive == true &&
                                        
                                        x.CostChangeId != costChange.Id)
                                    .OrderByDescending(x => x.CreatedAt)
                                    .FirstOrDefaultAsync();

                                if (latestPreviousPrimary != null)
                                {
                                    latestPreviousPrimary.IsPrimary = true;

                                    await WriteLog(
                                        $"RESET TO LATEST PRIMARY | ITEM: {detail.ItemId} | STORE: {store.StoreId} | COST: {latestPreviousPrimary.UnitCostExclTax}");
                                }
                                else
                                {
                                    await WriteLog(
                                        $"NO PREVIOUS PRIMARY FOUND | ITEM: {detail.ItemId} | STORE: {store.StoreId}");
                                }
                            }
                        }

                        costChange.Status = "COMPLETED";
                        costChange.IsSync = true;

                        await WriteLog($"MARKED TEMPORARY COST CHANGE {costChange.Id} AS COMPLETED");
                    }

                    await context.SaveChangesAsync(stoppingToken);

                    await WriteLog($"SAVE CHANGES SUCCESS");
                    await WriteLog($"RUN #{_runCount} END");
                    await WriteLog($"--------------------------------------------------");

                    Console.WriteLine($"[SUCCESS #{_runCount}] Completed at {DateTime.Now:yyyy-MM-dd HH:mm:ss}");


                    await Task.Delay(
                        TimeSpan.FromSeconds(_settings.CostChangeDelaySeconds),
                        stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERROR #{_runCount}] {ex.Message}");

                    _logger.LogError(ex, "CostChangeWorker error");

                    var logFolder = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "Logs",
                        "CostChangeLog");

                    Directory.CreateDirectory(logFolder);

                    var errorLogFile = Path.Combine(
                        logFolder,
                        $"CostChange_Error_{DateTime.Now:yyyyMMdd}.txt");

                    var errorMessage =
                        $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR: {ex}{Environment.NewLine}";

                    await File.AppendAllTextAsync(errorLogFile, errorMessage);

                    await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
                }
            }

            Console.WriteLine($"[STOP] CostChangeWorker stopped at {DateTime.Now}");
        }
    }
}