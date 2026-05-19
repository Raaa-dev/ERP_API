using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ItemDepartment
{
    public int Id { get; set; }

    public int ItemDivisionId { get; set; }

    public string DepartmentCode { get; set; } = null!;

    public string DepartmentDescription { get; set; } = null!;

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

    public virtual ICollection<ItemCategory> ItemCategories { get; set; } = new List<ItemCategory>();

    public virtual ItemDivision ItemDivision { get; set; } = null!;

    public virtual ICollection<ItemMaster> ItemMasters { get; set; } = new List<ItemMaster>();

    public virtual ICollection<ItemSegment> ItemSegments { get; set; } = new List<ItemSegment>();

    public virtual ICollection<ItemSubCategory> ItemSubCategories { get; set; } = new List<ItemSubCategory>();
}
