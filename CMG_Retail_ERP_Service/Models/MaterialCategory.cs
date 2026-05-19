using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class MaterialCategory
{
    public int Id { get; set; }

    public string? CategoryNameEn { get; set; }

    public string? CategoryNameKh { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? DeletedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
