using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto
{
    public class PurchaseRequestUpdateDto
    {
        //[Range(1, int.MaxValue, ErrorMessage = "Company ID must be positive.")]
        //[Required(ErrorMessage = "Company ID is required.")]
        //public int CompanyId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Store ID must be positive.")]
        [Required(ErrorMessage = "Store ID is required.")]
        public int StoreId { get; set; }


        public DateOnly? DeliveryDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Delivery Location ID must be positive.")]
        public int? DeliveryLocationId { get; set; }

        [Required(ErrorMessage = "Purchase Request Details is required.")]
        public List<PurchaseRequestDetailUpdateDto>? PurchaseRequestDetails { get; set; }
    }


    public class PurchaseRequestStatusUpdateDto
    {
        public string? Remark { get; set; }
    }
}
