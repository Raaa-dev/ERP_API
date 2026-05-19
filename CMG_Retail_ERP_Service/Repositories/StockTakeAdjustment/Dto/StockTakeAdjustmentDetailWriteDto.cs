using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.StockTakeAdjustment.Dto
{
    public class StockTakeAdjustmentDetailWriteDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Item ID must be positive.")]
        [Required(ErrorMessage = "Item ID is required.")]
        public int ItemId { get; set; }


        [Range(0, 1000000, ErrorMessage = "Adjustment Qty must be between 0 and 1,000,000.")]
        [Required(ErrorMessage = "Adjustment Qty is required.")]
        public decimal AdjustmentQty { get; set; }
    }
}
