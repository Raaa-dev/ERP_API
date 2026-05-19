using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PermissionGroup
{
    public int Id { get; set; }

    public string NameEn { get; set; } = null!;

    public string? NameKh { get; set; }

    public bool IsActive { get; set; }

    public short DisplayOrder { get; set; }

    public int? ParentId { get; set; }

    public virtual ICollection<PermissionGroup> InverseParent { get; set; } = new List<PermissionGroup>();

    public virtual PermissionGroup? Parent { get; set; }

    public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();
}
