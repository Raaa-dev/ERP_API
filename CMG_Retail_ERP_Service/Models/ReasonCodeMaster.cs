using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ReasonCodeMaster
{
    public int Id { get; set; }

    public string ReasonCode { get; set; } = null!;

    public string ReasonCodeDescription { get; set; } = null!;

    /// <summary>
    /// ADJUSTMENT_BY_QUANTITY_AND_COST, ADJUSTMENT_BY_COST, ADJUSTMENT_BY_QUANTITY
    /// To input reason type with the following options:
    /// •	Adjustment by Quantity and Cost
    /// •	Adjustment by Cost
    /// •	Adjustment by Quantity
    /// </summary>
    public string ReasonType { get; set; } = null!;

    public bool IsActive { get; set; }

    /// <summary>
    /// GOODS_RECEIVING, GOODS_RETURN, INVOICE_MATCHING, TRANSFER, ADJUSTMENT, DISPOSAL, IMPLODE_EXPLODE, STOCKTAKE, CUSTOMER RETURN, SALES_COST
    /// 
    /// To select and define the reason group with the following options:
    /// •	Goods Receiving
    /// •	Goods Return
    /// •	Invoice Matching
    /// •	Transfer
    /// •	Adjustment
    /// •	Disposal
    /// •	Implode/Explode
    /// •	Stocktake
    /// •	Customer Return
    /// Sales Cost
    /// </summary>
    public string ReasonGroup { get; set; } = null!;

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

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<DisposalHeader> DisposalHeaders { get; set; } = new List<DisposalHeader>();

    public virtual ICollection<GoodsReturnHeader> GoodsReturnHeaders { get; set; } = new List<GoodsReturnHeader>();

    public virtual ICollection<ImplodeExplodeHeader> ImplodeExplodeHeaders { get; set; } = new List<ImplodeExplodeHeader>();

    public virtual ICollection<InventoryAdjustmentHeader> InventoryAdjustmentHeaders { get; set; } = new List<InventoryAdjustmentHeader>();

    public virtual ICollection<TransferHeader> TransferHeaders { get; set; } = new List<TransferHeader>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
