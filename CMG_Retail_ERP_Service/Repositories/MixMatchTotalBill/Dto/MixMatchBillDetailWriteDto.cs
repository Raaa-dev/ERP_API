using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill.Dto
{
    public class MixMatchBillDetailWriteDto
    {

        [Range(1, int.MaxValue, ErrorMessage = "Item ID must be positive.")]
        [Required(ErrorMessage = "Item ID is required.")]
        public int ItemId { get; set; }

        /// <summary>
        /// Input offer unit price value or free quantity.
        /// </summary>
        [Required(ErrorMessage = "Offer Value is required.")]
        public decimal OfferValue { get; set; }

        /// <summary>
        /// Maximum offer triggers for item (limit for the transaction).
        /// </summary>
        [Required(ErrorMessage = "Max Offer Qty is required.")]
        public decimal MaxOfferQty { get; set; }
    }
}
