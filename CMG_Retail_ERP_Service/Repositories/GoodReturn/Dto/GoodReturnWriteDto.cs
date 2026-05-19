using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;

namespace CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto
{
    public class GoodReturnWriteDto
    {

        [Range(1, int.MaxValue, ErrorMessage = "Supplier ID must be positive.")]
        [Required(ErrorMessage = "Supplier ID is required.")]
        public int SupplierId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Supplier Contract ID must be positive.")]
        [Required(ErrorMessage = "Supplier Contract ID is required.")]
        public int SupplierContractId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Store ID must be positive.")]
        [Required(ErrorMessage = "Store ID is required.")]
        public int StoreId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Division ID must be positive.")]
        [Required(ErrorMessage = "Division ID is required.")]
        public int DivisionId { get; set; }

        public string? SupplierConfirmNote { get; set; }

        public int? ReasonCodeId { get; set; }

        [Required(ErrorMessage = "Good Return Details is required.")]
        public List<GoodReturnDetailWriteDto>? GoodsReturnDetails { get; set; }
    }
}
