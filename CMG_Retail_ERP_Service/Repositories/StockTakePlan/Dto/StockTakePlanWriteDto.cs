using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StockTakePlan.Dto
{
    public class StockTakePlanWriteDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Store ID must be positive.")]
        [Required(ErrorMessage = "Store ID is required.")]
        public int StoreId { get; set; }


        [Required(ErrorMessage = "Plan Name is required.")]
        public string PlanName { get; set; } = null!;

        [Required(ErrorMessage = "Freezing Date is required.")]
        public DateOnly FreezingDate { get; set; }


        /// <summary>
        /// MONTHLY, BI_ANNUAL, ANNUAL
        /// 
        /// •	Monthly: To count by month.
        /// •	Bi-Annual: To count by half a year.
        /// •	Annual: To count one time per year.
        /// </summary>
        [RegularExpression(
           "^(MONTHLY|BI_ANNUAL|ANNUAL)$",
           ErrorMessage = "Stock Take Type must be one of: MONTHLY, BI_ANNUAL, ANNUAL."
        )]
        [Required(ErrorMessage = "Stock Take Type is required.")]
        public string StockTakeType { get; set; } = null!;

        [Required(ErrorMessage = "Stock Take Plan Division is required.")]
        public List<StockTakePlanDivisionMapWriteDto>? StockTakePlanDivisionMaps { get; set; }

    }
}
