using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Country.Dto;
using CMG_Retail_ERP_Service.Repositories.CreditTerm.Dto;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;
using CMG_Retail_ERP_Service.Repositories.StateProvince.Dto;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Customer.Dto
{
    public class CustomerReadDto
    {
        public int Id { get; set; }

        public string CustomerNameEn { get; set; } = null!;

        public string CustomerNameKh { get; set; } = null!;

        public int CurrencyId { get; set; }

        public bool IsTaxCustomer { get; set; }

        public string AccountingCustomerId { get; set; } = null!;

        public string? ContactPerson { get; set; }
        public string CustomerGroup { get; set; } = null!;
        public string CustomerType { get; set; } = null!;
        public string CustomerSource { get; set; } = null!;

        public string CustomerCode { get; set; } = null!;

        public int? SupplierId { get; set; }

        public int? SupplierContractId { get; set; }

        public int CreditTermId { get; set; }

        public string? TaxRegistrationNo { get; set; }

        public bool IsTaxExempted { get; set; }

        public string? TaxExemptionCertificateNo { get; set; }

        public int CountryId { get; set; }

        public int StateProvinceId { get; set; }

        public string Postcode { get; set; } = null!;

        public string AddressEn { get; set; } = null!;

        public string AddressKh { get; set; } = null!;

        public string? ContactNumber { get; set; }

        public string Email { get; set; } = null!;

        public string? PaymentMethod { get; set; }

        public string? CustomerBankCode { get; set; }

        public string? CustomerAccountBankNo { get; set; }

        public string? CustomerAccountBranchCode { get; set; }

        public string? CustomerBankSwiftCode { get; set; }
        public int? CreatedByUserId { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? UpdatedByUserId { get; set; }
        public bool IsActive { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public virtual CountryReadDto Country { get; set; } = null!;

        public virtual UserReadDto? CreatedByUser { get; set; }

        public virtual CreditTermReadDto CreditTerm { get; set; } = null!;

        public virtual CurrencyReadDto Currency { get; set; } = null!;

        public virtual StateProvinceReadDto StateProvince { get; set; } = null!;

        public virtual SupplierReadDto? Supplier { get; set; }

        public virtual SupplierContractReadDto? SupplierContract { get; set; }

        public virtual UserReadDto? UpdatedByUser { get; set; }
    }
}
