using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StockTakeAdjustment.Dto
{
    public class StockTakeAdjustmentDetailReadDto
    {
        public int Id { get; set; }

        public int? StockTakeAdjustmentId { get; set; }

        public decimal AdjustmentQty { get; set; }

        public int StockTakePlanId { get; set; }

        public ItemMasterReadDto Item { get; set; }

        public ItemDivisionReadDto Division { get; set; }

    }
}
