using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Country.Dto;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;
using CMG_Retail_ERP_Service.Repositories.StateProvince.Dto;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Supplier.Dto
{
    public class SupplierReadDto
    {
        public int Id { get; set; }

        public string SupplierNameEn { get; set; } = null!;

        public string SupplierNameKh { get; set; } = null!;

        public bool IsActive { get; set; }

        public string SupplierCode { get; set; } = null!;

        public string TaxRegistrationNo { get; set; } = null!;

        public string AddressEn { get; set; } = null!;

        public string AddressKh { get; set; } = null!;

        public string? Email { get; set; }

        public string? ContactPerson { get; set; }

        /// <summary>
        /// LOCAL, INDENT
        /// </summary>
        public string SupplierSource { get; set; } = null!;

        /// <summary>
        /// TRADE,NON_TRADE
        /// </summary>
        public string SupplierType { get; set; } = null!;

        public bool IsTaxSupplier { get; set; }

        public string? Position { get; set; }

        public string? PhoneNumber { get; set; }


        public int CountryId { get; set; }

        public string? Postcode { get; set; }

        /// <summary>
        /// CASH, BANK_TRANSFER, VOUCHER, CREDIT_CARD, SALES_ON_CREDIT, CHEQUE, OTHER
        /// •	Cash
        /// •	Bank Transfer
        /// •	Voucher
        /// •	Credit Card
        /// •	Sales on Credit
        /// •	Cheque
        /// •	Other
        /// </summary>
        public string? PaymentMethod { get; set; }

        public string? SupplierBankCode { get; set; }

        public string? SupplierBankAccountNo { get; set; }

        public string? SupplierBankBranchCode { get; set; }

        public string? SupplierBankSwiftCode { get; set; }

        public string? BeneficiaryName { get; set; }

        public bool IsLandingCostFactor { get; set; }

        public int? PrimaryContractId { get; set; }

        public bool IsAllowTelegram { get; set; }

        public bool IsAllowEmail { get; set; }

        public int CurrencyId { get; set; }

        public string? PoSendMethod { get; set; }

        public string? NotificationEmail { get; set; }

        public string? TelegramPhoneNumber { get; set; }
        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public PrimaryContractReadDto? PrimaryContract { get; set; }
        public CurrencyReadDto? Currency { get; set; }

        public CountryReadDto Country { get; set; }

        public SupplierStateProvinceReadDto StateProvince { get; set; }

        public UserReadDto CreatedByUser { get; set; }

        public UserReadDto UpdatedByUser { get; set; }


    }


    public class SupplierStateProvinceReadDto
    {
        public int Id { get; set; }
        public string? StateCode { get; set; }
        public string? StateName { get; set; }
        public bool IsActive { get; set; }

    }

    public class PrimaryContractReadDto
    {
        public int Id { get; set; }
        public string ContractCode { get; set; } = null!;
        public string ContractType { get; set; } = null!;
        public string? ConditionType { get; set; }
        public decimal? MinimumBuyingLimit { get; set; }
        public bool IsReturnableSupplier { get; set; }
        public bool IsActive { get; set; }

    }

}
