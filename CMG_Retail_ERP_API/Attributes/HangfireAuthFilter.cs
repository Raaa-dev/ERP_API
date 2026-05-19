using Hangfire.Annotations;
using Hangfire.Dashboard;

namespace CMG_Retail_ERP_API.Attributes;

public class HangfireAuthFilter : IDashboardAuthorizationFilter
{
    public bool Authorize([NotNull] DashboardContext context) => true;
}
