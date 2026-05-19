using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CustomerSpecialPriceImportLogDetail
{
    public int Id { get; set; }

    public int ImportLogId { get; set; }

    public int RowNumber { get; set; }

    public string? ItemCode { get; set; }

    public decimal? NewPrice { get; set; }

    public string Status { get; set; } = null!;

    public string? ErrorMessage { get; set; }

    public int? CustomerSpecialPriceDetailId { get; set; }

    public virtual CustomerSpecialPriceDetail? CustomerSpecialPriceDetail { get; set; }

    public virtual CustomerSpecialPriceImportLog ImportLog { get; set; } = null!;
}
