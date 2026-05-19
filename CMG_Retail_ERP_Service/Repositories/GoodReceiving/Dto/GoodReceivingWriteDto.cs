using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;

namespace CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto
{
    public class GoodReceivingWriteDto
    {



        [Range(1, int.MaxValue, ErrorMessage = "Receiving Store ID must be positive.")]
        [Required(ErrorMessage = "Receiving Store ID is required.")]
        public int ReceivingStoreId { get; set; }

        [Required(ErrorMessage = "PO Number is required.")]
        public int? PoId { get; set; }


        [Required(ErrorMessage = "DO Number is required.")]
        public string DoNumber { get; set; } = null!;


        [Required(ErrorMessage = "Good receiving is required.")]
        public List<GoodReceivingDetailWriteDto>? GoodReceivingDetails { get; set; }


    }
}
