using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SaleOrderInvoiceDetail
{
    public int Id { get; set; }

    public int SaleOrderInvoiceId { get; set; }

    public int DeliveryOrderDetailId { get; set; }

    public decimal InvoiceQty { get; set; }

    public virtual DeliveryOrderDetail DeliveryOrderDetail { get; set; } = null!;

    public virtual SaleOrderInvoiceHeader SaleOrderInvoice { get; set; } = null!;
}
