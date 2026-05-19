using CMG_Retail_ERP_Service.Enums;
using CMG_Retail_ERP_Service.Services.POS;
using CMG_Retail_ERP_Service.Services.POS.Dto;
using Hangfire;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CMG_Retail_ERP_API.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public class POSSyncAttribute(POSSyncActions action) : BasePOSAttribute(action)
{
    public override async Task Execute(ActionExecutingContext context, ActionExecutedContext responseContext, POSApiGroup group, string tenant)
    {
        var sync = context.HttpContext.RequestServices.GetService<IBackgroundJobClient>();
        if (sync is null || Action != POSSyncActions.Login) return;
        string id = sync.Enqueue<IPOSService>($"{group.Name}-{tenant}".ToLower(), p => p.Login(group.Url, tenant));
    }
}
