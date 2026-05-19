using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using System.ComponentModel.DataAnnotations;
namespace CMG_Retail_ERP_Service.Repositories.Disposal.Dto
{

        public class DisposalWriteDto
        {
            [Range(1, int.MaxValue, ErrorMessage = "Supplier ID must be positive.")]
            [Required(ErrorMessage = "Supplier ID is required.")]
            public int SupplierId { get; set; }

            [Range(1, int.MaxValue, ErrorMessage = "Supplier Contract ID must be positive.")]
            [Required(ErrorMessage = "Supplier Contract ID is required.")]
            public int SupplierContractId { get; set; }

            [Range(1, int.MaxValue, ErrorMessage = "Company ID must be positive.")]
            [Required(ErrorMessage = "Company ID is required.")]
            public int CompanyId { get; set; }

            [Range(1, int.MaxValue, ErrorMessage = "Store ID must be positive.")]
            [Required(ErrorMessage = "Store ID is required.")]
            public int StoreId { get; set; }

            [Range(1, int.MaxValue, ErrorMessage = "Division ID must be positive.")]
            [Required(ErrorMessage = "Division ID is required.")]
            public int DivisionId { get; set; }

            public int? ReasonCodeId { get; set; }

            public string? Remark { get; set; }

            [Required(ErrorMessage = "Disposal Details are required.")]
            [MinLength(1, ErrorMessage = "At least one disposal detail is required.")]
            public List<DisposalDetailWriteDto> DisposalDetails { get; set; } = new List<DisposalDetailWriteDto>();
        }

        public class DisposalDetailWriteDto
        {
            [Range(1, int.MaxValue, ErrorMessage = "Item Store ID must be positive.")]
            [Required(ErrorMessage = "Item Store ID is required.")]
            public int ItemStoreId { get; set; }

            [Range(1, 1000000, ErrorMessage = "Qty must be greater than zero and below 1000000.")]
            public decimal Qty { get; set; }
            
            public string? BatchNo { get; set; }

            public DateOnly? ExpiryDate { get; set; }

            public long? InventoryBatchId { get; set; }

        }
}
