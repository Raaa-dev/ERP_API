using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ItemStoreMap
{
    public int Id { get; set; }

    public int ItemId { get; set; }

    public int StoreId { get; set; }

    public bool IsActive { get; set; }

    public int StoreGroupId { get; set; }

    public bool IsSyncPos { get; set; }

    public int? ItemSupplierPrimaryId { get; set; }

    public int? ItemSellingPricePrimaryId { get; set; }

    public int? ItemSellingWholesalePrimaryId { get; set; }

    public int? ItemSellingDeliveryMartPrimaryId { get; set; }

    public virtual ICollection<ConsignmentPurchaseDetail> ConsignmentPurchaseDetails { get; set; } = new List<ConsignmentPurchaseDetail>();

    public virtual ICollection<CustomerSpecialPriceDetail> CustomerSpecialPriceDetails { get; set; } = new List<CustomerSpecialPriceDetail>();

    public virtual ICollection<DisposalDetail> DisposalDetails { get; set; } = new List<DisposalDetail>();

    public virtual ICollection<GoodReceivingDetail> GoodReceivingDetails { get; set; } = new List<GoodReceivingDetail>();

    public virtual ICollection<GoodsReturnCollectionDetail> GoodsReturnCollectionDetails { get; set; } = new List<GoodsReturnCollectionDetail>();

    public virtual ICollection<GoodsReturnDetail> GoodsReturnDetails { get; set; } = new List<GoodsReturnDetail>();

    public virtual ICollection<ImplodeExplodeDetail> ImplodeExplodeDetails { get; set; } = new List<ImplodeExplodeDetail>();

    public virtual ICollection<ImplodeExplodeHeader> ImplodeExplodeHeaders { get; set; } = new List<ImplodeExplodeHeader>();

    public virtual ICollection<InventoryAdjustmentDetail> InventoryAdjustmentDetails { get; set; } = new List<InventoryAdjustmentDetail>();

    public virtual ICollection<InvoiceMatchingProformaInvoice> InvoiceMatchingProformaInvoices { get; set; } = new List<InvoiceMatchingProformaInvoice>();

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ICollection<ItemCostLedger> ItemCostLedgers { get; set; } = new List<ItemCostLedger>();

    public virtual ItemSellingPriceMap? ItemSellingDeliveryMartPrimary { get; set; }

    public virtual ItemSellingPriceMap? ItemSellingPricePrimary { get; set; }

    public virtual ItemSellingPriceMap? ItemSellingWholesalePrimary { get; set; }

    public virtual ItemSupplierMap? ItemSupplierPrimary { get; set; }

    public virtual ICollection<PurchaseOrderDetail> PurchaseOrderDetails { get; set; } = new List<PurchaseOrderDetail>();

    public virtual ICollection<PurchaseRequestDetail> PurchaseRequestDetails { get; set; } = new List<PurchaseRequestDetail>();

    public virtual ICollection<SaleOrderDetail> SaleOrderDetails { get; set; } = new List<SaleOrderDetail>();

    public virtual ICollection<SoInvoiceCreditNoteDetail> SoInvoiceCreditNoteDetails { get; set; } = new List<SoInvoiceCreditNoteDetail>();

    public virtual ICollection<SoInvoiceDebitNoteDetail> SoInvoiceDebitNoteDetails { get; set; } = new List<SoInvoiceDebitNoteDetail>();

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual StoreGroup StoreGroup { get; set; } = null!;

    public virtual ICollection<TransferDetail> TransferDetails { get; set; } = new List<TransferDetail>();

    public virtual ICollection<TransferVarianceDetail> TransferVarianceDetails { get; set; } = new List<TransferVarianceDetail>();

    public virtual ICollection<TransferVerifyInDetail> TransferVerifyInDetails { get; set; } = new List<TransferVerifyInDetail>();
}
