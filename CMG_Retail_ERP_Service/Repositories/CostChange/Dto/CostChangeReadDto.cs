using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.CostChange.Dto
{
    public class CostChangeReadDto
    {
        public int Id { get; set; }

        public string CostChangeCode { get; set; } = null!;

        public string CostChangeName { get; set; } = null!;

        public int CompanyId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }



        /// <summary>
        /// PERMANENT, TEMPORARY
        /// •	Permanent: Effective date start from start date
        /// •	Temporary: Effective date start from start date and end on end date
        /// </summary>
        public string TransactionType { get; set; } = null!;

        public string? Remarks { get; set; }

        public int SupplierId { get; set; }

        public int SupplierContractId { get; set; }

        /// <summary>
        /// System auto-generate priority of the price change, the priority will allow user to change later. System will prioritize the lower priority number to be effective over the larger priority number cost change
        /// </summary>
        public short? Priority { get; set; }


        /// <summary>
        /// DRAFTED,EFFECTED
        /// </summary>
        public string Status { get; set; } = null!;

        public bool IsActive { get; set; }

        public bool IsSync { get; set; }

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



        public UserReadDto? CreatedByUser { get; set; }

        public UserReadDto? UpdatedByUser { get; set; }

        public CostChangeSupplierReadDto? Supplier { get; set; }

        public CostChangeSupplierContractReadDto? SupplierContract { get; set; }
        public CostChangeCompanyReadDto? Company { get; set; }

        public List<CostChangeStoreMapReadDto>? CostChangeStoreMaps { get; set; }
        public List<CostChangeDetailReadDto>? CostChangeDetails { get; set; }
        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }

    }

    public class CostChangeCompanyReadDto
    {
        public int Id { get; set; }
        public string CompanyCode { get; set; } = null!;
        public string CompanyNameEn { get; set; } = null!;
    }

    public class CostChangeSupplierReadDto
    {
        public int Id { get; set; }

        public string SupplierNameEn { get; set; } = null!;

        public string SupplierNameKh { get; set; } = null!;

        public bool IsActive { get; set; }

        public string SupplierCode { get; set; } = null!;

        public string? TaxRegistrationNo { get; set; }

        public string AddressEn { get; set; } = null!;

        public string AddressKh { get; set; } = null!;

        public string? Email { get; set; }

        public string? ContactPerson { get; set; }

        /// <summary>
        /// LOCAL, INDENT
        /// 
        /// LOCAL =  Direct Purchase
        /// </summary>
        public string SupplierSource { get; set; } = null!;

        /// <summary>
        /// TRADE,NON_TRADE
        /// </summary>
        public string SupplierType { get; set; } = null!;

        public bool IsTaxSupplier { get; set; }

        public string? Position { get; set; }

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

        /// <summary>
        /// To input the supplier’s bank number
        /// </summary>
        public string? SupplierBankAccountNo { get; set; }

        /// <summary>
        /// To input the supplier’s bank branch code.
        /// </summary>
        public string? SupplierBankBranchCode { get; set; }

        /// <summary>
        /// To input the supplier’s bank SWIFT code.
        /// </summary>
        public string? SupplierBankSwiftCode { get; set; }

        /// <summary>
        /// To input the supplier beneficiary name.
        /// </summary>
        public string? BeneficiaryName { get; set; }

        public bool IsLandingCostFactor { get; set; }

        public string? PhoneNumber { get; set; }

        public int StateProvinceId { get; set; }

        public bool IsAllowTelegram { get; set; }

        public bool IsAllowEmail { get; set; }

        public int CurrencyId { get; set; }

        public string? NotificationEmail { get; set; }

        public string? TelegramPhoneNumber { get; set; }


    }

    public class CostChangeSupplierContractReadDto
    {
        public int Id { get; set; }

        /// <summary>
        /// Auto-generated by the system after saving the contract master record with the following format:
        /// [Contract Type Prefix + Supplier Code + Sequence 2 digits]
        /// i.	Direct Purchase: [D + Supplier Code + Sequence 2 digits]
        /// e.g., D-10000101
        /// ii.	Consignment: [C + Supplier Code + Sequence 2 digits]
        /// e.g., C-10000101
        /// </summary>
        public string ContractCode { get; set; } = null!;

        public int CreditTermId { get; set; }

        /// <summary>
        /// DIRECT_PURCHASE,CONSIGNMENT
        /// </summary>
        public string ContractType { get; set; } = null!;

        public int SupplierId { get; set; }

        public DateOnly ContractEffectiveStartDate { get; set; }

        public DateOnly ContractEffectiveEndDate { get; set; }

        public string AccountingVendorId { get; set; } = null!;

        public bool IsPrimaryContract { get; set; }

        /// <summary>
        /// FIXED_MARGIN_PERCENTAGE
        /// •	Fixed Margin Percentage
        /// </summary>
        public string MarginCalculationMethod { get; set; } = null!;

        public decimal FixedMarginPercentage { get; set; }

        public bool IsTaxSupplier { get; set; }

        public string? TaxRegistrationNo { get; set; }

        /// <summary>
        /// Supplier item purchase cost tax rate with
        /// options available from tax master (Tax Input type)
        /// The item cost with tax calculation will be based on this setting. on use for SAP integration not mapping with item
        /// </summary>
        public int? PurchaseTaxRateId { get; set; }

        public bool? Monday { get; set; }

        public bool? Tuesday { get; set; }

        public bool? Wednesday { get; set; }

        public bool? Thursday { get; set; }

        public bool? Friday { get; set; }

        public bool? Saturday { get; set; }

        public bool? Sunday { get; set; }

        /// <summary>
        /// Start count from approved PO
        /// </summary>
        public short OrderLeadingTime { get; set; }

        /// <summary>
        /// CURRENCY, QUANTITY
        /// </summary>
        public string? ConditionType { get; set; }

        /// <summary>
        /// To input the minimum buying limit value based on condition type:
        /// •	If selects “Currency” type, system expects input in currency (e.g., USD 500 minimum).
        /// •	If selects “Quantity” type, system expects input in units (e.g., 100 pcs minimum)
        /// </summary>
        public decimal? MinimumBuyingLimit { get; set; }

        /// <summary>
        /// Yes/No flag that determines whether supplier contract is returnable.
        /// </summary>
        public bool IsReturnableSupplier { get; set; }

        /// <summary>
        /// Yes/No flag that determines whether supplier will deliver items to warehouse.
        /// </summary>
        public bool IsDeliveryToWarehouse { get; set; }

        public bool IsActive { get; set; }

        public TaxReadDto? PurchaseTaxRate { get; set; }


    }

}
