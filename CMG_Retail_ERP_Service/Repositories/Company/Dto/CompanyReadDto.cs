using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Country.Dto;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;
using CMG_Retail_ERP_Service.Repositories.StateProvince.Dto;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Company.Dto
{
    public class CompanyReadDto
    {
        public int Id { get; set; }
        public string CompanyCode { get; set; } = null!;

        public string CompanyNameEn { get; set; } = null!;

        public string CompanyAddressEn { get; set; } = null!;

        public string CompanyAddressKh { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public string Email { get; set; } = null!;

        public bool IsActive { get; set; }

        public string TaxRegistrationNo { get; set; } = null!;

        public string FinanceSystemCode { get; set; } = null!;

        public int CurrencyId { get; set; }

        public int? CreatedByUserId { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? UpdatedByUserId { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int TaxRetailId { get; set; }

        public int TaxCostId { get; set; }

        public string CompanyNameKh { get; set; } = null!;

        public int CountryId { get; set; }

        public int StateProvinceId { get; set; }

        //public virtual ICollection<CostChangeHeader> CostChangeHeaders { get; set; } = new List<CostChangeHeader>();
        public bool? IsDefault { get; set; }

        public virtual CountryReadDto Country { get; set; } = null!;

        public virtual UserReadDto? CreatedByUser { get; set; }

        public CompanyCurrencyReadDto Currency { get; set; } = null!;
        public virtual TaxReadDto TaxCost { get; set; } = null!;

        public virtual TaxReadDto TaxRetail { get; set; } = null!;

        public virtual UserReadDto? UpdatedByUser { get; set; }
        public CompanyStateProvinceReadDto StateProvince { get; set; } = null!;

        //public virtual ICollection<DisposalHeader> DisposalHeaders { get; set; } = new List<DisposalHeader>();

        //public virtual ICollection<GoodReceivingHeader> GoodReceivingHeaders { get; set; } = new List<GoodReceivingHeader>();

        //public virtual ICollection<InvoiceFormMaster> InvoiceFormMasters { get; set; } = new List<InvoiceFormMaster>();

        //public virtual ICollection<InvoiceMatchingHeader> InvoiceMatchingHeaders { get; set; } = new List<InvoiceMatchingHeader>();

        //public virtual ICollection<ItemDivision> ItemDivisions { get; set; } = new List<ItemDivision>();

        //public virtual ICollection<PriceChangeHeader> PriceChangeHeaders { get; set; } = new List<PriceChangeHeader>();

        //public virtual ICollection<PurchaseOrderHeader> PurchaseOrderHeaders { get; set; } = new List<PurchaseOrderHeader>();

        //public virtual ICollection<PurchaseRequestHeader> PurchaseRequestHeaders { get; set; } = new List<PurchaseRequestHeader>();

        //public virtual ICollection<SalesOrderHeader> SalesOrderHeaders { get; set; } = new List<SalesOrderHeader>();

        //public virtual ICollection<SalesReceiptHeader> SalesReceiptHeaders { get; set; } = new List<SalesReceiptHeader>();


        //public virtual ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

        //public virtual ICollection<StockTakeHeader> StockTakeHeaders { get; set; } = new List<StockTakeHeader>();

        //public virtual ICollection<StoreMaster> StoreMasters { get; set; } = new List<StoreMaster>();

        //public virtual ICollection<SupplierRebate> SupplierRebates { get; set; } = new List<SupplierRebate>();


    }

    public class CompanyCurrencyReadDto
    {
        public int Id { get; set; }
        public string CurrencyCode { get; set; } = null!;
        public string CurrencyDescription { get; set; } = null!;
        public string CurrencySymbol { get; set; } = null!;
        public bool IsBaseCurrency { get; set; }
        public bool IsActive { get; set; }
    }
    public class CompanyStateProvinceReadDto
    {
        public int Id { get; set; }
        public string? StateCode { get; set; }
        public string? StateName { get; set; }
        public bool IsActive { get; set; }
    }

}
