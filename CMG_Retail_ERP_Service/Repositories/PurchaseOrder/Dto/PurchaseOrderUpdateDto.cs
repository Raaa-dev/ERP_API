using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;

namespace CMG_Retail_ERP_Service.Repositories.PurchaseOrder.Dto
{
    public class PurchaseOrderUpdateDto
    {



        [Required(ErrorMessage = "Purchase Order Details is required.")]
        public List<PurchaseOrderDetailUpdateDto>? PurchaseOrderDetails { get; set; }

    }

    public class PurchaseOrderStatusUpdateDto
    {
        public string? Remark { get; set; }
    }
}
