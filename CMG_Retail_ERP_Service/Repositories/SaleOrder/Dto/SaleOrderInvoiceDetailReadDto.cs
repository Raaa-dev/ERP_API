namespace CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto
{
    public class SaleOrderInvoiceDetailReadDto
    {
        public int Id { get; set; }

        public int SaleOrderInvoiceId { get; set; }

        public int DeliveryOrderDetailId { get; set; }

        public string ItemCode { get; set; }
        public string ItemDescription { get; set; }
        public string UomName {get;set;}
        public string TaxCode {get;set;}
        
        
        
        public Double Quantity { get; set; }
        public string BatchExpiryDate { get; set; }
        public Double UnitCost {get;set;}
        public Double UnitPriceExcTax {get;set;}
        
        public Double UnitPriceIncTax {get;set;}
        public Double TaxAmount {get;set;}
        public Double TotalAmount {get;set;}
        
        
    }
}