using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.Customer.Dto;
using CMG_Retail_ERP_Service.Repositories.ImportLog.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.RebateCodeMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Rebate.Dto
{
    public class RebateReadDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int StoreId { get; set; }
        public int SupplierId { get; set; }
        public int SupplierContractId { get; set; }
        public int RebateCodeId { get; set; }
        public string PeriodType { get; set; } = null!;
        public string RebatePeriod { get; set; } = null!;
        public string DivisionId { get; set; } = null!;
        public decimal? NetPurchaseAmount { get; set; }
        public decimal RebateAmountWithoutTax { get; set; }
        public decimal RebateTaxAmount { get; set; }
        public decimal TotalRebateAmount { get; set; }
        public decimal? ExchangeRate { get; set; }
        public decimal? TotalRebateAmountInKhr { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? RefInvoiceNumber { get; set; }
        public string CreationMethod { get; set; } = null!;
        public string Status { get; set; } = null!;
        public int? CreatedByUserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedByUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public UserReadDto? CreatedByUser { get; set; }
        public UserReadDto? UpdatedByUser { get; set; }
        public CustomerReadDto Customer { get; set; }= null!;
        public CompanyReadDto Company { get; set; }= null!;
        public StoreReadDto Store { get; set; }= null!;
        public SupplierReadDto Supplier { get; set; } = null!;
        public ItemDivisionReadDto Division { get; set; } = null!;
        public SupplierContractReadDto SupplierContract { get; set; } = null!;
        public RebateCodeMasterReadDto RebateCode { get; set; } = null!;
        public ImportLogReadDto ImportLog { get; set; } = null!;
    }
}