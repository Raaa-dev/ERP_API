using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CurrencyMaster
{
    public int Id { get; set; }

    public string CurrencyCode { get; set; } = null!;

    public string CurrencyDescription { get; set; } = null!;

    public string CurrencySymbol { get; set; } = null!;

    public bool IsBaseCurrency { get; set; }

    public bool IsActive { get; set; }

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

    public bool IsUsed { get; set; }

    public virtual ICollection<CompanyMaster> CompanyMasters { get; set; } = new List<CompanyMaster>();

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<CustomerMaster> CustomerMasters { get; set; } = new List<CustomerMaster>();

    public virtual ICollection<ExchangeRateMaster> ExchangeRateMasterFromCurrencies { get; set; } = new List<ExchangeRateMaster>();

    public virtual ICollection<ExchangeRateMaster> ExchangeRateMasterToCurrencies { get; set; } = new List<ExchangeRateMaster>();

    public virtual ICollection<InvoiceMatchingHeader> InvoiceMatchingHeaders { get; set; } = new List<InvoiceMatchingHeader>();

    public virtual ICollection<PaymentMethodMaster> PaymentMethodMasters { get; set; } = new List<PaymentMethodMaster>();

    public virtual ICollection<PurchaseOrderHeader> PurchaseOrderHeaders { get; set; } = new List<PurchaseOrderHeader>();

    public virtual ICollection<SupplierMaster> SupplierMasters { get; set; } = new List<SupplierMaster>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
