using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class MaterialUnit
{
    public int Id { get; set; }

    public string? NameEn { get; set; }

    public string? NameKh { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
