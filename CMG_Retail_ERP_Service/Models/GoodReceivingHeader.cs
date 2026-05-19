using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class GoodReceivingHeader
{
    public int Id { get; set; }

    public string GrNumber { get; set; } = null!;

    public int CompanyId { get; set; }

    public int ReceivingStoreId { get; set; }

    public DateTime? GrDate { get; set; }

    /// <summary>
    /// DRAFTED, SUBMITTED, PENDING_LCF, COMPLETED_RECEIVED, COMPLETED_MATCHING
    /// 
    /// - Drafted: Receiver create receiving and save. 
    /// - Pending LCF: applicable only on indent receiving. This status happened after indent receiving updated. 
    /// - Completed Received: Store supervisor update receiving. 
    /// - Completed Matching: Invoice Matching is Updated.
    /// </summary>
    public string Status { get; set; } = null!;

    public int PoId { get; set; }

    public string DoNumber { get; set; } = null!;

    /// <summary>
    /// Auto-populated from Purchase Order
    /// </summary>
    public int SupplierId { get; set; }

    /// <summary>
    /// Auto-populated from Purchase Order
    /// </summary>
    public int SupplierContractId { get; set; }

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

    public decimal TotalReceivedQty { get; set; }

    public decimal TotalFocReceivedQty { get; set; }

    public int? ReceivedByUserId { get; set; }

    public int? CompletedMatchingByUserId { get; set; }

    public decimal? TotalCostExclTax { get; set; }

    public decimal? TotalTaxAmount { get; set; }

    public decimal? TotalCostInclTax { get; set; }

    public int? PurchaseTaxRateId { get; set; }

    public decimal? PurchaseTaxRatePercentage { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CompletedMatchingByUser { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<GoodReceivingDetail> GoodReceivingDetails { get; set; } = new List<GoodReceivingDetail>();

    public virtual ICollection<InventoryBatch> InventoryBatches { get; set; } = new List<InventoryBatch>();

    public virtual ICollection<InvoiceMatchingProformaInvoice> InvoiceMatchingProformaInvoices { get; set; } = new List<InvoiceMatchingProformaInvoice>();

    public virtual ICollection<LandingCostAllocationHeader> LandingCostAllocationHeaders { get; set; } = new List<LandingCostAllocationHeader>();

    public virtual PurchaseOrderHeader Po { get; set; } = null!;

    public virtual TaxMaster? PurchaseTaxRate { get; set; }

    public virtual UserMaster? ReceivedByUser { get; set; }

    public virtual StoreMaster ReceivingStore { get; set; } = null!;

    public virtual SupplierMaster Supplier { get; set; } = null!;

    public virtual SupplierContractMaster SupplierContract { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
