using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SupplierMaster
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

    public int? PrimaryContractId { get; set; }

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

    public string? PhoneNumber { get; set; }

    public int StateProvinceId { get; set; }

    public bool IsAllowTelegram { get; set; }

    public bool IsAllowEmail { get; set; }

    public int CurrencyId { get; set; }

    public string? NotificationEmail { get; set; }

    public string? TelegramPhoneNumber { get; set; }

    /// <summary>
    /// PRINT_ONLY, TELEGRAM, EMAIL
    /// </summary>
    public string? PoSendMethod { get; set; }

    public virtual ICollection<ConsignmentMarginMaster> ConsignmentMarginMasters { get; set; } = new List<ConsignmentMarginMaster>();

    public virtual ICollection<ConsignmentPurchaseHeader> ConsignmentPurchaseHeaders { get; set; } = new List<ConsignmentPurchaseHeader>();

    public virtual ICollection<CostChangeHeader> CostChangeHeaders { get; set; } = new List<CostChangeHeader>();

    public virtual CountryMaster Country { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual CurrencyMaster Currency { get; set; } = null!;

    public virtual ICollection<CustomerMaster> CustomerMasters { get; set; } = new List<CustomerMaster>();

    public virtual ICollection<DisposalHeader> DisposalHeaders { get; set; } = new List<DisposalHeader>();

    public virtual ICollection<GoodReceivingHeader> GoodReceivingHeaders { get; set; } = new List<GoodReceivingHeader>();

    public virtual ICollection<GoodsReturnCollectionHeader> GoodsReturnCollectionHeaders { get; set; } = new List<GoodsReturnCollectionHeader>();

    public virtual ICollection<GoodsReturnHeader> GoodsReturnHeaders { get; set; } = new List<GoodsReturnHeader>();

    public virtual ICollection<InvoiceMatchingHeader> InvoiceMatchingHeaders { get; set; } = new List<InvoiceMatchingHeader>();

    public virtual ICollection<ItemSupplierMap> ItemSupplierMaps { get; set; } = new List<ItemSupplierMap>();

    public virtual ICollection<LandingCostAllocationDetail> LandingCostAllocationDetails { get; set; } = new List<LandingCostAllocationDetail>();

    public virtual SupplierContractMaster? PrimaryContract { get; set; }

    public virtual ICollection<PurchaseOrderHeader> PurchaseOrderHeaders { get; set; } = new List<PurchaseOrderHeader>();

    public virtual StateProvinceMaster StateProvince { get; set; } = null!;

    public virtual ICollection<SupplierContractMaster> SupplierContractMasters { get; set; } = new List<SupplierContractMaster>();

    public virtual ICollection<SupplierRebate> SupplierRebates { get; set; } = new List<SupplierRebate>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
