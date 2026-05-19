using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class Material
{
    public int Id { get; set; }

    public int? MaterialCategoryId { get; set; }

    public string MaterialCode { get; set; } = null!;

    public string MaterialNameEn { get; set; } = null!;

    public string? MaterialNameKh { get; set; }

    public float? PerPallet { get; set; }

    public bool? IsActive { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? DeletedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public string? MaterialType { get; set; }

    public int? UnitId { get; set; }

    public virtual MaterialCategory? MaterialCategory { get; set; }

    public virtual MaterialUnit? Unit { get; set; }
}
