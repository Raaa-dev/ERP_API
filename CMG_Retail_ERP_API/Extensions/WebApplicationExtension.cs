using CMG_Retail_ERP_API.Attributes;
using Hangfire;

namespace CMG_Retail_ERP_API.Extensions;

public static class WebApplicationExtension
{
    public static WebApplication UsePOSSync(this WebApplication app)
    {
        app.UseHangfireDashboard("/pos-sync", new DashboardOptions
        {
            Authorization = [new HangfireAuthFilter()],
            DashboardTitle = "POS-SYNC-MONITER",
            DisplayNameFunc = (ctx, job) =>
            {
                string name = job.Method.Name;
                string temp = name.ToLower();
                string[] namesOfCreate = ["create", "item"];
                string[] namesOfUpdate = ["update", "item"];
                name = temp switch
                {
                    _ when temp.Contains("login") => "Login to POS",
                    _ when temp.Contains("create") => temp.Contains("multiple") switch
                    {
                        true when temp.Contains("batch") => "Add multiple item batches or stocks to POS",
                        true => "Add multiple items to POS",
                        _ when temp.Contains("batch") => "Add a new item batch or stock to POS",
                        _ => "Add a new item to POS",
                    },
                    _ when temp.Contains("update") => temp.Contains("multiple") switch
                    {
                        true when temp.Contains("batch") => "Update multiple item batches or stocks in POS",
                        true => "Update multiple items in POS",
                        _ when temp.Contains("batch") => "Update an item batch or stock in POS",
                        _ => "Update an item in POS",
                    },
                    _ when temp.Contains("filter") => temp.Contains("batch") switch
                    {
                        true => "Filter item batches or stocks",
                        _ => "Filter items",
                    },
                    _ when temp.Contains("test") => "Test item",
                    _ => name,
                };
                return name;
            }
        });
        return app;
    }
}
