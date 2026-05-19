using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class FileLocation
{
    public int Id { get; set; }

    public string FilePath { get; set; } = null!;

    public string FileType { get; set; } = null!;

    public int RefId { get; set; }

    public string FileName { get; set; } = null!;

    public string FileLink { get; set; } = null!;

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? CreatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    public string Location { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<ItemImage> ItemImages { get; set; } = new List<ItemImage>();

    public virtual ICollection<UserMaster> UserMasters { get; set; } = new List<UserMaster>();
}
