using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class Translate
{
    public int Id { get; set; }

    public string Description { get; set; } = null!;

    public string? NameEn { get; set; }

    public string? NameKh { get; set; }
}
