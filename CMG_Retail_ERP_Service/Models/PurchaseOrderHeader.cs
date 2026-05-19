using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PurchaseOrderHeader
{
    public int Id { get; set; }

    /// <summary>
    /// POD+STORECODE+YY+000001
    /// </summary>
    public string PurchaseOrderNo { get; set; } = null!;

    /// <summary>
    /// Auto Generate from PR
    /// </summary>
    public string? PurchaseRequestNo { get; set; }

    /// <summary>
    /// Auto Generate from PR
    /// </summary>
    public int CompanyId { get; set; }

    /// <summary>
    /// Auto Generate from PR
    /// </summary>
    public int StoreId { get; set; }

    /// <summary>
    /// Auto Generate from PR Detail
    /// </summary>
    public int SupplierId { get; set; }

    /// <summary>
    /// Auto Generate from PR Detail
    /// </summary>
    public int SupplierContractId { get; set; }

    /// <summary>
    /// Auto Generate from Supplier
    /// </summary>
    public int CurrencyId { get; set; }

    /// <summary>
    /// Auto populated from Supplier contract
    /// PO Expiry Date = PO Released Date + Leading time
    /// PO Expiry Date = 15.12.2025 + 6 = 21.12.2025
    /// </summary>
    public DateOnly? PoExpiryDate { get; set; }

    /// <summary>
    /// HELD, REQUEST_FOR_APPROVAL, RELEASED, FIRST_LEVEL_RECEIVED, PARTIAL_DELIVERED, FULL_DELIVERED, REJECTED, CLOSED
    /// •	Held: PO status after PR was submitted
    /// •	Request for approval: PO requested for approval
    /// •	Released: PO has been released
    /// •	First Level Received: PO received first time
    /// •	Partial Delivered: Received partial item in PO
    /// •	Full delivered: Received all item in PO
    /// •	Rejected: PO was rejected by approver
    /// •	Closed: PO got over expiry date
    /// </summary>
    public string Status { get; set; } = null!;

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

    public int? DeliveryLocationId { get; set; }

    public int? RefPrId { get; set; }

    public decimal SubTotal { get; set; }

    public int? PurchaseTaxRateId { get; set; }

    public decimal PurchaseTaxRatePercentage { get; set; }

    public decimal TotalTaxAmount { get; set; }

    public decimal GrandTotal { get; set; }

    public decimal TotalOrderedQty { get; set; }

    public decimal TotalReceivedQty { get; set; }

    public decimal TotalRemainingQty { get; set; }

    public decimal TotalFocQty { get; set; }

    public decimal TotalFocReceivedQty { get; set; }

    public DateTime? ReleasedDate { get; set; }

    public decimal MinimumBuyingLimit { get; set; }

    /// <summary>
    /// CURRENCY, QUANTITY
    /// </summary>
    public string? ConditionType { get; set; }

    public decimal OrderThreshold { get; set; }

    public short? OrderLeadingTime { get; set; }

    public int? SubmittedByUserId { get; set; }

    public DateTime? SubmittedDate { get; set; }

    public int? ApprovedByUserId { get; set; }

    public virtual UserMaster? ApprovedByUser { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual CurrencyMaster Currency { get; set; } = null!;

    public virtual DeliveryLocationMaster? DeliveryLocation { get; set; }

    public virtual ICollection<GoodReceivingHeader> GoodReceivingHeaders { get; set; } = new List<GoodReceivingHeader>();

    public virtual ICollection<PurchaseOrderDetail> PurchaseOrderDetails { get; set; } = new List<PurchaseOrderDetail>();

    public virtual TaxMaster? PurchaseTaxRate { get; set; }

    public virtual PurchaseRequestHeader? RefPr { get; set; }

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual UserMaster? SubmittedByUser { get; set; }

    public virtual SupplierMaster Supplier { get; set; } = null!;

    public virtual SupplierContractMaster SupplierContract { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
