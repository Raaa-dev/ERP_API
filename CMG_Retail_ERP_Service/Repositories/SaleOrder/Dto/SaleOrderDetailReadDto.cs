using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto
{
    public class SaleOrderDetailReadDto
    {
        public int Id { get; set; }
        public int SaleOrderId { get; set; }
        public int ItemStoreId { get; set; }

        // Item information (from ItemStore navigation)
        public int? ItemId { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }

        public string? ItemName2 { get; set; }
        public string? ItemBarcode { get; set; }
        public string? UomDescription { get; set; }
        // Store information
        public int? StoreId { get; set; }
        public int? BatchId { get; set; }
        public string? StoreName { get; set; }

        public decimal Qty { get; set; }
        public string? BatchNumber { get; set; }
        public DateOnly? ExpiryDate { get; set; }
        public decimal UnitCost { get; set; }
        public decimal UnitPriceIncTax { get; set; }
        
        public decimal UnitPriceExclTax { get; set; }

        public decimal CancelledQty { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal Margin { get; set; }
        public decimal TotalAmount { get; set; }
        public int RetailTaxId { get; set; }
        public string? RetailTaxCode { get; set; }
        public string? RetailTaxName { get; set; }
        public decimal RetailTaxRatePercentage { get; set; }

        public string? BatchControlItem { get; set; }

        public List<BatchExpirySelectDto>? BatchExpirySelect { get; set; }

        // Delivery tracking (from DeliveryOrderDetails)
        public decimal DeliveredQty { get; set; }
        public decimal RemainingQty { get; set; }


        
    }

    public class BatchExpirySelectDto
    {
        public string Title { get; set; } = null!;
        public string Value { get; set; } = null!;
        public string BatchNumber { get; set; } = null!;
        public string ExpiryDate { get; set; } = null!;

    }

}
