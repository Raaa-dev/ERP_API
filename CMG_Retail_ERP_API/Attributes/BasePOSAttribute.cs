using CMG_Retail_ERP_Service.Enums;
using CMG_Retail_ERP_Service.Services.POS.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CMG_Retail_ERP_API.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public abstract class BasePOSAttribute(POSSyncActions action) : Attribute, IAsyncActionFilter
{
    public readonly POSSyncActions Action = action;
    public abstract Task Execute(ActionExecutingContext context, ActionExecutedContext responseContext, POSApiGroup group, string tenant);
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (context.HttpContext.Items.ContainsKey("tenants")) context.HttpContext.Items["items"] = Array.Empty<string>();
        var res = await next();
        if (res.Result is not ObjectResult o || (o.StatusCode is < 200 or >= 300) || o.Value is null) return;
        ITelegramService? telegram = context.HttpContext.RequestServices.GetService<ITelegramService>();
        ILogger<POSSyncAttribute>? logger = context.HttpContext.RequestServices.GetService<ILogger<POSSyncAttribute>>();
        async Task onError(Exception e)
        {
            if (telegram is not null) await telegram.SendMessageAsync($"Faild to add jobs to sync with exception: {e.Message}");
            if (logger is null) return;
            logger.LogError($"Faild to add jobs to sync with exception: {e.Message}");
            string logDir = Path.Combine(AppContext.BaseDirectory, "logs");
            if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);
            string logPath = Path.Combine(logDir, $"pos_sync_errors_{DateTime.Now:yyyyMMdd}.log");
            List<string> logLines = [];
            logLines.Add($"\n-----------------------------");
            if (!string.IsNullOrEmpty(e.StackTrace)) logLines.Add($"- location: {e.Source}");
            if (!string.IsNullOrEmpty(e.Message)) logLines.Add($"- message: {e.Message}");
            if (!string.IsNullOrEmpty(e.StackTrace)) logLines.Add($"- details: {e.StackTrace}");
            if (!string.IsNullOrEmpty(e.InnerException?.Source)) logLines.Add($"- inner location: {e.InnerException.Source}");
            if (!string.IsNullOrEmpty(e.InnerException?.Message)) logLines.Add($"- inner message: {e.InnerException.Message}");
            if (!string.IsNullOrEmpty(e.InnerException?.StackTrace)) logLines.Add($"- inner details: {e.InnerException.StackTrace}");
            if (logLines.Count <= 1) logLines.Add("no error details");
            logLines.Add("----------------------------\n");
            File.WriteAllLines(logPath, logLines);
        }
        try
        {
            var config = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
            POSApiGroup[] groups = [.. config.GetSection("POS:ApiGroups").GetChildren().Select(c => new
            {
                enabled = c.GetValue<bool>("Enabled"),
                name = c.Key,
                url = c.GetValue<string>("Url") ?? "",
                tenants = c.GetValue<string>("Tenants")?.Split(",").Select(t => t.Trim()).ToArray() ?? [],
            }).Where(c => c.enabled && c.tenants.Length > 0  && !string.IsNullOrEmpty(c.url)).Select(c => new POSApiGroup
            {
                Name = c.name,
                Url = c.url,
                Tenants = c.tenants,
            })];
            if (context.HttpContext.Items.TryGetValue("tenants", out var stores) && stores is string[] ctxTentns && ctxTentns.Length > 0)
            {
                groups = [.. groups.Select(g =>
                {
                    g.Tenants = [.. g.Tenants.Where(tn => ctxTentns.Contains(tn))];
                    return g;
                }).Where(g => g.Tenants.Length > 0)];
            }
            if (groups.Length < 1) throw new Exception("Invalid POS settings!");

            foreach (var g in groups)
            {
                foreach (var tn in g.Tenants)
                {
                    try
                    {
                        await Execute(context, res, g, tn);
                    }
                    catch (Exception ex)
                    {
                        await onError(ex);
                        continue;
                    }
                }
            }
        }
        catch (Exception e)
        {
            await onError(e);
        }
    }
}
