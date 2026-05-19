namespace CMG_Retail_ERP_Service.Repositories.DeliveryOrder.Dto
{
    public class SaleOrderDetailSummaryDto
    {
        public int Id { get; set; }
        public int ItemStoreId { get; set; }
        public decimal Qty { get; set; }
        public decimal UnitPriceIncTax { get; set; }
        public string? ItemDescription { get; set; }

    }
}
