using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class TaxMaster
{
    public int Id { get; set; }

    public string TaxCode { get; set; } = null!;

    public string TaxDescription { get; set; } = null!;

    /// <summary>
    /// Percentage only if input 10, the system will record as 10%
    /// </summary>
    public decimal TaxRatePercentage { get; set; }

    public bool IsActive { get; set; }

    /// <summary>
    /// INPUT_TAX, OUTPUT_TAX
    /// </summary>
    public string TaxType { get; set; } = null!;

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

    public virtual ICollection<CompanyMaster> CompanyMasterTaxCosts { get; set; } = new List<CompanyMaster>();

    public virtual ICollection<CompanyMaster> CompanyMasterTaxRetails { get; set; } = new List<CompanyMaster>();

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<GoodReceivingDetail> GoodReceivingDetails { get; set; } = new List<GoodReceivingDetail>();

    public virtual ICollection<GoodReceivingHeader> GoodReceivingHeaders { get; set; } = new List<GoodReceivingHeader>();

    public virtual ICollection<GoodsReturnCollectionHeader> GoodsReturnCollectionHeaders { get; set; } = new List<GoodsReturnCollectionHeader>();

    public virtual ICollection<InvoiceMatchingHeader> InvoiceMatchingHeaders { get; set; } = new List<InvoiceMatchingHeader>();

    public virtual ICollection<InvoiceMatchingInvoice> InvoiceMatchingInvoices { get; set; } = new List<InvoiceMatchingInvoice>();

    public virtual ICollection<InvoiceMatchingProformaInvoice> InvoiceMatchingProformaInvoices { get; set; } = new List<InvoiceMatchingProformaInvoice>();

    public virtual ICollection<ItemSellingPriceMap> ItemSellingPriceMapTaxRates { get; set; } = new List<ItemSellingPriceMap>();

    public virtual ICollection<ItemSellingPriceMap> ItemSellingPriceMapUnitCostExclTaxNavigations { get; set; } = new List<ItemSellingPriceMap>();

    public virtual ICollection<ItemSupplierMap> ItemSupplierMaps { get; set; } = new List<ItemSupplierMap>();

    public virtual ICollection<PurchaseOrderHeader> PurchaseOrderHeaders { get; set; } = new List<PurchaseOrderHeader>();

    public virtual ICollection<RebateCodeMaster> RebateCodeMasters { get; set; } = new List<RebateCodeMaster>();

    public virtual ICollection<SaleOrderDetail> SaleOrderDetails { get; set; } = new List<SaleOrderDetail>();

    public virtual ICollection<SupplierContractMaster> SupplierContractMasters { get; set; } = new List<SupplierContractMaster>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
