using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ItemDivision
{
    public int Id { get; set; }

    public string DivisionCode { get; set; } = null!;

    public string DivisionDescription { get; set; } = null!;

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

    public int CompanyId { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<DisposalHeader> DisposalHeaders { get; set; } = new List<DisposalHeader>();

    public virtual ICollection<GoodsReturnCollectionHeader> GoodsReturnCollectionHeaders { get; set; } = new List<GoodsReturnCollectionHeader>();

    public virtual ICollection<GoodsReturnHeader> GoodsReturnHeaders { get; set; } = new List<GoodsReturnHeader>();

    public virtual ICollection<InventoryAdjustmentHeader> InventoryAdjustmentHeaders { get; set; } = new List<InventoryAdjustmentHeader>();

    public virtual ICollection<ItemCategory> ItemCategories { get; set; } = new List<ItemCategory>();

    public virtual ICollection<ItemDepartment> ItemDepartments { get; set; } = new List<ItemDepartment>();

    public virtual ICollection<ItemMaster> ItemMasters { get; set; } = new List<ItemMaster>();

    public virtual ICollection<ItemSegment> ItemSegments { get; set; } = new List<ItemSegment>();

    public virtual ICollection<ItemSubCategory> ItemSubCategories { get; set; } = new List<ItemSubCategory>();

    public virtual ICollection<StockTakeAdjustmentAudit> StockTakeAdjustmentAudits { get; set; } = new List<StockTakeAdjustmentAudit>();

    public virtual ICollection<StockTakeAdjustmentDetail> StockTakeAdjustmentDetails { get; set; } = new List<StockTakeAdjustmentDetail>();

    public virtual ICollection<StockTakePlanDetail> StockTakePlanDetails { get; set; } = new List<StockTakePlanDetail>();

    public virtual ICollection<StockTakePlanDivisionMap> StockTakePlanDivisionMaps { get; set; } = new List<StockTakePlanDivisionMap>();

    public virtual ICollection<StockTakeSubmissionDetail> StockTakeSubmissionDetails { get; set; } = new List<StockTakeSubmissionDetail>();

    public virtual ICollection<SupplierRebate> SupplierRebates { get; set; } = new List<SupplierRebate>();

    public virtual ICollection<TransferHeader> TransferHeaders { get; set; } = new List<TransferHeader>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
