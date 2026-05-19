using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CustomerSpecialPriceDetail
{
    public int Id { get; set; }

    public int CustomerSpecialPriceId { get; set; }

    public int ItemStoreId { get; set; }

    /// <summary>
    /// The specific price for this item (e.g., $14.00).
    /// </summary>
    public decimal NewPrice { get; set; }

    public decimal CurrentPrice { get; set; }

    public decimal Margin { get; set; }

    public virtual CustomerSpecialPriceHeader CustomerSpecialPrice { get; set; } = null!;

    public virtual ICollection<CustomerSpecialPriceImportLogDetail> CustomerSpecialPriceImportLogDetails { get; set; } = new List<CustomerSpecialPriceImportLogDetail>();

    public virtual ItemStoreMap ItemStore { get; set; } = null!;
}
