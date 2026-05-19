using CMG_Retail_ERP_Service.Enums;
using CMG_Retail_ERP_Service.Services.POS;
using CMG_Retail_ERP_Service.Services.POS.Dto;
using CMG_Retail_ERP_Service.Services.POS.Utilities;
using Hangfire;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CMG_Retail_ERP_API.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public class POSSyncWithPayloadAttribute<TMapper>(POSSyncActions action) : BasePOSAttribute(action) where TMapper : new()
{
    public override async Task Execute(ActionExecutingContext context, ActionExecutedContext responseContext, POSApiGroup group, string tenant)
    {
        if (responseContext.Result is not ObjectResult o || o.Value == null) return;
        TMapper mapper = new();
        //var sync = context.HttpContext.RequestServices.GetService<IBackgroundJobClient>() ?? throw new Exception("Invalid POS settings!");
        IPOSService pos = context.HttpContext.RequestServices.GetRequiredService<IPOSService>();
        string queueName = $"{group.Name}-{tenant}".ToLower();
        Func<Task>? act = Action switch
        {
            POSSyncActions.CreateItem => async () =>
            {
                POSItemSyncRequestMapper map = (mapper as POSItemSyncRequestMapper)!;
                var dto = map.Map(o.Value)!;
                await pos.CreateItem(dto, group.Url, tenant);
                //sync.Enqueue<IPOSService>(queueName, p => p.CreateItem(dto, group.Url, tenant));
            }
            ,
            POSSyncActions.UpdateItem => async () =>
            {
                POSItemSyncRequestMapper map = (mapper as POSItemSyncRequestMapper)!;
                var dto = map.Map(o.Value)!;
                await pos.UpdateItem(dto, group.Url, tenant);
                //sync.Enqueue<IPOSService>(queueName, p => p.UpdateItem(dto, group.Url, tenant));
            }
            ,
            POSSyncActions.CreateMultiItems => async () =>
            {
                POSMultipleItemsSyncRequestMapper map = (mapper as POSMultipleItemsSyncRequestMapper)!;
                var dto = map.Map(o.Value)!;
                await pos.CreateMultipleItems(dto, group.Url, tenant);
                //sync.Enqueue<IPOSService>(queueName, p => p.CreateMultipleItems(dto, group.Url, tenant));
            }
            ,
            POSSyncActions.UpdateMultiItems => async () =>
            {
                POSMultipleItemsSyncRequestMapper map = (mapper as POSMultipleItemsSyncRequestMapper)!;
                var dto = map.Map(o.Value)!;
                await pos.UpdateMultipleItems(dto, group.Url, tenant);
                //sync.Enqueue<IPOSService>(queueName, p => p.UpdateMultipleItems(dto, group.Url, tenant));
            }
            ,
            POSSyncActions.CreateItemBatch => async () =>
            {
                POSItemBatchSyncRequestMapper map = (mapper as POSItemBatchSyncRequestMapper)!;
                var dto = map.Map(o.Value)!;
                await pos.CreateItemBatch(dto, group.Url, tenant);
            }
            ,
            POSSyncActions.UpdateItemBatch => async () =>
            {
                POSItemBatchSyncRequestMapper map = (mapper as POSItemBatchSyncRequestMapper)!;
                var dto = map.Map(o.Value)!;
                await pos.UpdateItemBatch(dto, group.Url, tenant);
            }
            ,
            POSSyncActions.CreateMultiItemBatches => async () =>
            {
                POSMultipleItemBatchesSyncRequestMapper map = (mapper as POSMultipleItemBatchesSyncRequestMapper)!;
                var dto = map.Map(o.Value)!;
                await pos.CreateMultipleItemBatches(dto, group.Url, tenant);
            }
            ,
            POSSyncActions.UpdateMultiItemBatches => async () =>
            {
                POSMultipleItemBatchesSyncRequestMapper map = (mapper as POSMultipleItemBatchesSyncRequestMapper)!;
                var dto = map.Map(o.Value)!;
                await pos.UpdateMultipleItemBatches(dto, group.Url, tenant);
            }
            ,
            POSSyncActions.FilterItems => async () =>
            {
                POSItemsFilterRequestMapper map = (mapper as POSItemsFilterRequestMapper)!;
                var dto = map.Map(o.Value)!;
                await pos.FilterItems(dto, group.Url, tenant);
            }
            ,
            POSSyncActions.FilterItemBatches => async () =>
            {
                POSItemBatchesFilterRequestMapper map = (mapper as POSItemBatchesFilterRequestMapper)!;
                var dto = map.Map(o.Value)!;
                await pos.FilterItemBatches(dto, group.Url, tenant);
            }
            ,
            POSSyncActions.Test => async () =>
            {
                POSItemSyncRequestMapper map = (mapper as POSItemSyncRequestMapper)!;
                var dto = map.Map(o.Value)!;
                pos.TestItem(dto, group.Url, tenant);
            }
            ,
            POSSyncActions.UpdateItemsStatus => async () =>
            {
                (string sku, string status)[] dto = (mapper as (string sku, string status)[])!;
                await pos.UpdateItemsStatus(dto, group.Url, tenant);
            }
            ,
            _ => null,
        };
        if (act is not null) await act.Invoke();
    }
}
