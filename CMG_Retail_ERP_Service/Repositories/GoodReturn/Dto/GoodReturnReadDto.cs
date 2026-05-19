using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;
using CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto
{
    public class GoodReturnReadDto
    {
        public int Id { get; set; }

        /// <summary>
        /// System-generated unique return number.
        /// </summary>
        public string ReturnNumber { get; set; } = null!;

        public int SupplierId { get; set; }

        public int SupplierContractId { get; set; }

        public int StoreId { get; set; }

        public int? ApprovedByUserId { get; set; }

        public DateTime? ApprovalDate { get; set; }

        /// <summary>
        /// DRAFTED, SUBMITTED, REJECTED, COLLECTED
        /// 
        /// •	Drafted: User created return.
        /// •	Submitted: User submitted return for approve.
        /// •	Rejected: User rejected submit transaction.
        /// •	Collected: User update collected return.
        /// </summary>
        public string Status { get; set; } = null!;

        public int DivisionId { get; set; }

        public string? SupplierConfirmNote { get; set; }

        public int CompanyId { get; set; }

        public int? ReasonCodeId { get; set; }

        public decimal? TotalReturnQty { get; set; }

        public decimal? TotalCollectedQty { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public int? CreatedByUserId { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public int? UpdatedByUserId { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        public DateTime? CollectedDate { get; set; }

        public int? CollectedByUserId { get; set; }

        public GoodReturnCompanyReadDto Company { get; set; } = null!;

        public ItemDivisionReadDto Division { get; set; } = null!;


        public ReasonCodeMasterReadDto? ReasonCode { get; set; }

        public GoodReturnStoreReadDto Store { get; set; } = null!;

        public CostChangeSupplierReadDto Supplier { get; set; } = null!;

        public CostChangeSupplierContractReadDto SupplierContract { get; set; } = null!;

        public List<GoodReturnDetailReadDto>? GoodsReturnDetails { get; set; }

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }

    }

    public class GoodReturnCompanyReadDto
    {
        public int Id { get; set; }
        public string CompanyCode { get; set; } = null!;
        public string CompanyNameEn { get; set; } = null!;

        public string CompanyNameKh { get; set; } = null!;

        public string CompanyAddressEn { get; set; } = null!;

        public string CompanyAddressKh { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public string Email { get; set; } = null!;

        public bool IsActive { get; set; }

        public string TaxRegistrationNo { get; set; } = null!;

        public string FinanceSystemCode { get; set; } = null!;

        public int CurrencyId { get; set; }

        public int TaxRetailId { get; set; }

        public int TaxCostId { get; set; }


    }

    public class GoodReturnStoreReadDto
    {
        public int Id { get; set; }

        public string StoreCode { get; set; } = null!;

        public string StoreNameEn { get; set; } = null!;

        public string StoreNameKh { get; set; } = null!;

        public int StoreGroupId { get; set; }

        public int? StateProvinceId { get; set; }

        public int CountryId { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }

        public bool IsActive { get; set; }

        public int CompanyId { get; set; }

        public string StoreShortName { get; set; } = null!;

        public string FinanceSystemCode { get; set; } = null!;

        public string StoreAddressEn { get; set; } = null!;

        public string StoreAddressKh { get; set; } = null!;


        public string StoreType { get; set; } = null!;

        public string TaxRegistrationNo { get; set; } = null!;

        public DateOnly? DateOpened { get; set; }

        public string Postcode { get; set; } = null!;

        public int? StoreManagerUserId { get; set; }

        public bool IsScanningStore { get; set; }

    }

    public class GoodReturnSupplierReadDto
    {
        public int Id { get; set; }

        public string SupplierNameEn { get; set; } = null!;

        public string SupplierNameKh { get; set; } = null!;

        public string SupplierCode { get; set; } = null!;

        public bool IsActive { get; set; }

    }

    public class GoodReturnSupplierContractReadDto
    {
        public int Id { get; set; }

        public string ContractCode { get; set; } = null!;

        public string ContractType { get; set; } = null!;

        public bool IsActive { get; set; }

    }

}
