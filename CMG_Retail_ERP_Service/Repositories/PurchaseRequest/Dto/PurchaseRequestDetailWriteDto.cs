using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto
{
    public class PurchaseRequestDetailWriteDto
    {

        [Range(1, int.MaxValue, ErrorMessage = "Item Store ID must be positive.")]
        [Required(ErrorMessage = "Item Store ID is required.")]
        public int ItemStoreId { get; set; }


        [Range(1, 1000000, ErrorMessage = "Order Qty must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "Order Qty is required.")]
        public decimal OrderQty { get; set; }



    }
}
