using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CustomerMaster
{
    public int Id { get; set; }

    public string CustomerNameEn { get; set; } = null!;

    public string CustomerNameKh { get; set; } = null!;

    public int CurrencyId { get; set; }

    public bool IsTaxCustomer { get; set; }

    public string AccountingCustomerId { get; set; } = null!;

    public string? ContactPerson { get; set; }

    /// <summary>
    /// INTERNAL_CUSTOMER, EXTERNAL_CUSTOMER
    /// </summary>
    public string CustomerGroup { get; set; } = null!;

    /// <summary>
    /// GENERAL_CUSTOMER, SUPPLIER_REBATE
    /// </summary>
    public string CustomerType { get; set; } = null!;

    /// <summary>
    /// LOCAL, INDENT
    /// </summary>
    public string CustomerSource { get; set; } = null!;

    /// <summary>
    /// Auto generate by db
    /// </summary>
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

    /// <summary>
    /// CASH, BANK_TRANSFER, VOUCHER, CREDIT_CARD, SALES_ON_CREDIT, CHEQUE, OTHER
    /// </summary>
    public string? PaymentMethod { get; set; }

    public string? CustomerBankCode { get; set; }

    public string? CustomerAccountBankNo { get; set; }

    public string? CustomerAccountBranchCode { get; set; }

    public string? CustomerBankSwiftCode { get; set; }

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

    public bool IsActive { get; set; }

    public virtual CountryMaster Country { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual CreditTermMaster CreditTerm { get; set; } = null!;

    public virtual CurrencyMaster Currency { get; set; } = null!;

    public virtual ICollection<CustomerSpecialPriceHeader> CustomerSpecialPriceHeaders { get; set; } = new List<CustomerSpecialPriceHeader>();

    public virtual ICollection<DeliveryOrderHeader> DeliveryOrderHeaders { get; set; } = new List<DeliveryOrderHeader>();

    public virtual ICollection<SalesOrderHeader> SalesOrderHeaders { get; set; } = new List<SalesOrderHeader>();

    public virtual ICollection<SoInvoiceCreditNoteHeader> SoInvoiceCreditNoteHeaders { get; set; } = new List<SoInvoiceCreditNoteHeader>();

    public virtual ICollection<SoInvoiceDebitNoteHeader> SoInvoiceDebitNoteHeaders { get; set; } = new List<SoInvoiceDebitNoteHeader>();

    public virtual StateProvinceMaster StateProvince { get; set; } = null!;

    public virtual SupplierMaster? Supplier { get; set; }

    public virtual SupplierContractMaster? SupplierContract { get; set; }

    public virtual ICollection<SupplierRebate> SupplierRebates { get; set; } = new List<SupplierRebate>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
