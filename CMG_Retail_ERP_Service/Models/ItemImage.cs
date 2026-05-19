using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ItemImage
{
    public int Id { get; set; }

    public int FileLocationId { get; set; }

    public int ItemId { get; set; }

    public bool IsPrimary { get; set; }

    public virtual FileLocation FileLocation { get; set; } = null!;

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ICollection<ItemMaster> ItemMasters { get; set; } = new List<ItemMaster>();
}
