using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.InventoryAdjustment.Dto
{
    public class InventoryAdjustmentDetailWriteDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Item Store ID must be positive.")]
        [Required(ErrorMessage = "Item Store ID is required.")]
        public int ItemStoreId { get; set; }

        /// <summary>
        /// To input qty for adjust. Total Qty –/+ Qty to adjust.
        /// </summary>
        [Range(1, 1000000, ErrorMessage = "Qty To Adjust must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "Qty To Adjust is required.")]
        public decimal? QtyToAdjust { get; set; }

        /// <summary>
        /// To input cost for adjust. Total cost –/+ cost to adjust.
        /// </summary>
        [Range(1, 1000000, ErrorMessage = "Cost To Adjust must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "Cost To Adjust is required.")]

        public decimal? CostToAdjust { get; set; }

        public string? BatchNumber { get; set; }

        public DateOnly? ExpiryDate { get; set; }


    }
}
