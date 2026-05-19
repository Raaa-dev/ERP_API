using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class Permission
{
    public int Id { get; set; }

    public string NameEn { get; set; } = null!;

    public string? NameKh { get; set; }

    public int PermissionGroupId { get; set; }

    public bool IsActive { get; set; }

    public short DisplayOrder { get; set; }

    public virtual PermissionGroup PermissionGroup { get; set; } = null!;

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();

    public virtual ICollection<UserMaster> Users { get; set; } = new List<UserMaster>();
}
