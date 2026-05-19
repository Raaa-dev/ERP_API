using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ItemGroupDetail
{
    public int Id { get; set; }

    public int ItemGroupId { get; set; }

    public int ItemId { get; set; }

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ItemGroupHeader ItemGroup { get; set; } = null!;
}
