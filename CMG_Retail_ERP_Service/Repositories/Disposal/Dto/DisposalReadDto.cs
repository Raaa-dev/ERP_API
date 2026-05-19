using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Disposal.Dto
{
    public class DisposalReadDto
    {
        public int Id { get; set; }
        public string DisposalNumber { get; set; } = null!;
        public int CompanyId { get; set; }
        public int StoreId { get; set; }
        public int DivisionId { get; set; }
        public int? ReasonCodeId { get; set; }
        public string? Remark { get; set; }

        /// <summary>
        /// DRAFTED, SUBMITTED, REJECTED, APPROVED
        /// </summary>
        public string Status { get; set; } = null!;

        public int SupplierId { get; set; }

        public int SupplierContractId { get; set; }
        public string? ApprovalStatus { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedByUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // ==========================
        // NESTED READ DTOs (Breaks Circular Refs)
        // ==========================
        
            
        
        public DisposalCompanyReadDto Company { get; set; } = null!;
        public DisposalStoreReadDto Store { get; set; } = null!;
        public ReasonCodeMasterReadDto? ReasonCode { get; set; } // Reusing existing DTO
        public DisposalSupplierReadDto Supplier { get; set; } = null!;

        public DisposalSupplierContractReadDto SupplierContract { get; set; } = null!;
        
        public List<DisposalDetailReadDto>? DisposalDetails { get; set; }
        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }
    }

    public class DisposalCompanyReadDto
    {
        public int Id { get; set; }
        public string CompanyCode { get; set; } = null!;
        public string CompanyNameEn { get; set; } = null!;
        public string TaxRegistrationNo { get; set; } = null!;
    }

    public class DisposalStoreReadDto
    {
        public int Id { get; set; }
        public string StoreCode { get; set; } = null!;
        public string StoreNameEn { get; set; } = null!;
        public string StoreShortName { get; set; } = null!;
    }
    
    

    public class DisposalSupplierReadDto
    {
        public int Id { get; set; }

        public string SupplierNameEn { get; set; } = null!;

        public string SupplierNameKh { get; set; } = null!;

        public string SupplierCode { get; set; } = null!;

        public bool IsActive { get; set; }

    }

    public class DisposalSupplierContractReadDto
    {
        public int Id { get; set; }

        public string ContractCode { get; set; } = null!;

        public string ContractType { get; set; } = null!;

        public bool IsActive { get; set; }

    }
}