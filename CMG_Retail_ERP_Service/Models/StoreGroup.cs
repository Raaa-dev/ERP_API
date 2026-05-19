using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class StoreGroup
{
    public int Id { get; set; }

    /// <summary>
    /// Allow only 2 digits
    /// </summary>
    public string StoreGroupCode { get; set; } = null!;

    public string StoreGroupName { get; set; } = null!;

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

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<ItemStoreMap> ItemStoreMaps { get; set; } = new List<ItemStoreMap>();

    public virtual ICollection<StoreMaster> StoreMasters { get; set; } = new List<StoreMaster>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
