using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using DocumentFormat.OpenXml.Office.Word;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CMG_Retail_ERP_Service.Helpers
{
    public static class InventoryHelper
    {
        public static async Task<Dictionary<int, decimal>>  GetUnitCostAsync(
                 DbContext context,
                 List<int> itemIds
             )
        {
            return await context.Set<ItemMaster>()
                .AsNoTracking()
                .Where(x => itemIds.Contains(x.Id))
                .Select(x => new
                {
                    x.Id,
                    UnitCost = x.ItemSupplierPrimary != null
                        ? x.ItemSupplierPrimary.UnitCostExclTax2dp
                        : 0
                })
                .ToDictionaryAsync(x => x.Id, x => x.UnitCost);
        }

        public static async Task<Dictionary<int, decimal>> GetRemainingStockQtyAsync(
                 DbContext context,
                 List<int> itemIds,
                 int storeId 
             )
        {
            return await context.Set<InventoryStockBalance>()
             .AsNoTracking()
             .Where(x => itemIds.Contains(x.ItemId))
             .Where(x => x.StoreId == storeId)
             .GroupBy(x => x.ItemId)
             .Select(g => new
             {
                 ItemId = g.Key,
                 QtyOnHand = g.Sum(x => x.QtyOnHand)
             })
             .ToDictionaryAsync(x => x.ItemId, x => x.QtyOnHand);
        }

        public static async Task<Dictionary<int, decimal>> GetRemainingStockBatchQtyAsync(
             DbContext context,
             int itemIds,
             int batchId,
             int storeId
         )
        {
            return await context.Set<InventoryStockBalance>()
                .AsNoTracking()
                .Where(x => x.ItemId == itemIds
                && x.BatchId == batchId
                && x.StoreId == storeId)
                .Select(x => new
                {
                    x.ItemId,
                    QtyAvailable = x.QtyAvailable
                })
                .ToDictionaryAsync(x => x.ItemId, x => x.QtyAvailable);
        }





        public static async Task<Dictionary<int, decimal>> GetAvgCostAsync(
                DbContext context,
                List<int> itemIds,
                int storeId
            )
        {
            return await context.Set<InventoryAvgCost>()
                .AsNoTracking()
                .Where(x => itemIds.Contains(x.ItemId))
                .Where(x => x.StoreId == storeId)
                .Select(x => new
                {
                    x.ItemId,
                    AvgCost = x.AvgCost2dp
                })
                .ToDictionaryAsync(x => x.ItemId, x => x.AvgCost);
        }



    }
}
