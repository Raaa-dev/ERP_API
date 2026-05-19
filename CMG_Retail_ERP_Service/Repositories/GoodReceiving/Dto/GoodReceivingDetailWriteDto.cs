using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto
{
    public class GoodReceivingDetailWriteDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "PO Line ID must be positive.")]
        [Required(ErrorMessage = "PO Line ID is required.")]
        public int PoLineId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Item Store ID must be positive.")]
        [Required(ErrorMessage = "Item Store ID is required.")]
        public int ItemStoreId { get; set; }

        [Range(1, 1000000, ErrorMessage = "Receiving Qty must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "Receiving Qty is required.")]
        public decimal ReceivingQty { get; set; }

        [Range(0, 1000000, ErrorMessage = "FOC Qty must be between zero and 1000000.")]
        public decimal? FocQty { get; set; }

        public string? BatchNo { get; set; }

        public DateOnly? ExpiryDate { get; set; }

    }
}
