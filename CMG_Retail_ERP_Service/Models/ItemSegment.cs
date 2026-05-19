using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ItemSegment
{
    public int Id { get; set; }

    public int ItemSubCategoryId { get; set; }

    public string SegmentCode { get; set; } = null!;

    public string SegmentDescription { get; set; } = null!;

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

    public int ItemCategoryId { get; set; }

    public int ItemDepartmentId { get; set; }

    public int ItemDivisionId { get; set; }

    public virtual ItemCategory ItemCategory { get; set; } = null!;

    public virtual ItemDepartment ItemDepartment { get; set; } = null!;

    public virtual ItemDivision ItemDivision { get; set; } = null!;

    public virtual ICollection<ItemMaster> ItemMasters { get; set; } = new List<ItemMaster>();

    public virtual ItemSubCategory ItemSubCategory { get; set; } = null!;
}
