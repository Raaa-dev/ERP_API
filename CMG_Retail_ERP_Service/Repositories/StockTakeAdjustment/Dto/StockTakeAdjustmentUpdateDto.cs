using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.StockTakeAdjustment.Dto
{
    public class StockTakeAdjustmentUpdateDto
    {


        [Range(1, int.MaxValue, ErrorMessage = "Store Take Plan ID must be positive.")]
        [Required(ErrorMessage = "Store Take Plan ID is required.")]
        public int StockTakePlanId { get; set; }

        [Required(ErrorMessage = "Stock Take Adjustment Detail is required.")]
        public List<StockTakeAdjustmentDetailWriteDto>? StockTakeAdjustmentDetails { get; set; }
    }
}
