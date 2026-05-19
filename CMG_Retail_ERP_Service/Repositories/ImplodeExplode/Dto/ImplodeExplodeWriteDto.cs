using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ImplodeExplode.Dto
{
    public class ImplodeExplodeWriteDto
    {
        //[Range(1, int.MaxValue, ErrorMessage = "Company ID must be positive.")]
        //[Required(ErrorMessage = "Company ID is required.")]
        //public int CompanyId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Store ID must be positive.")]
        [Required(ErrorMessage = "Store ID is required.")]
        public int StoreId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "BOM Item Store ID must be positive.")]
        [Required(ErrorMessage = "BOM Item Store ID is required.")]
        public int BomItemStoreId { get; set; }

        [Range(1, 1000000, ErrorMessage = "BOM Qty must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "BOM Qty is required.")]
        public decimal BomQty { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Reason Code ID must be positive.")]
        [Required(ErrorMessage = "Reason Code ID is required.")]
        public int ReasonCodeId { get; set; }

        public string? Remark { get; set; }

        public string? BatchNo { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        [Required(ErrorMessage = "Implode Explode Details is required.")]
        public List<ImplodeExplodeDetailWriteDto>? ImplodeExplodeDetails { get; set; }
    }
}
