using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto
{
    public class GoodReturnDetailUpdateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Item Store ID must be positive.")]
        [Required(ErrorMessage = "Item Store ID is required.")]
        public int ItemStoreId { get; set; }

        [Range(1, 1000000, ErrorMessage = "Qty must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "Qty is required.")]
        public decimal Qty { get; set; }

        /// <summary>
        /// Batch number of the item being returned.
        /// </summary>
        public string? BatchNo { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        public long? InventoryBatchId { get; set; }

    }
}
