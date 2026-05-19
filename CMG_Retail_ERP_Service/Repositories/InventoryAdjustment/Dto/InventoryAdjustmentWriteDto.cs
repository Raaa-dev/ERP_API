using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;

namespace CMG_Retail_ERP_Service.Repositories.InventoryAdjustment.Dto
{
    public class InventoryAdjustmentWriteDto
    {

        public string? AdjustmentNumber { get; set; }


        [Range(1, int.MaxValue, ErrorMessage = "Store ID must be positive.")]
        [Required(ErrorMessage = "Store ID is required.")]
        public int StoreId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Division ID must be positive.")]
        [Required(ErrorMessage = "Division ID is required.")]
        public int DivisionId { get; set; }

        /// <summary>
        /// OUT, IN
        /// 
        /// •	Out: To decrease inventory/cost
        /// •	In: To increase inventory/cost
        /// </summary>
        [RegularExpression(
               "^(OUT|IN)$",
               ErrorMessage = "Adjustment Type must be one of: OUT, IN."
            )]
        [Required(ErrorMessage = "Adjustment Type is required.")]
        public string AdjustmentType { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Reason Code must be positive.")]
        [Required(ErrorMessage = "Reason Code ID is required.")]
        public int? ReasonCodeId { get; set; }


        public string? Remark { get; set; }

        [Required(ErrorMessage = "Inventory Adjustment Details is required.")]
        public List<InventoryAdjustmentDetailWriteDto>? InventoryAdjustmentDetails { get; set; }




    }
}
