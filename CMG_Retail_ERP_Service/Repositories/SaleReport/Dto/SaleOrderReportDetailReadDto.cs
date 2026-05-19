namespace CMG_Retail_ERP_Service.Repositories.SaleReport.Dto
{
    public class SaleOrderReportDetailReadDto
    {
        public string? Store { get; set; }
        public DateOnly? CreatedDate { get; set; }
        public DateOnly? UpdatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public string? DocumentType { get; set; }
        public string? DocumentNumber { get; set; }
        public string? ChannelType { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? AccountNumber { get; set; }
        public string? Customer { get; set; }
        public string? CustomerGroup { get; set; }
        public string? Currency { get; set; }
        public string? Division { get; set; }
        public string? Department { get; set; }
        public string? Category { get; set; }
        public string? SubCategory { get; set; }
        public string? Segement { get; set; }
        public string? ItemCode { get; set; }
        public string? Description { get; set; }
        public string? UomDescription { get; set; }
        public string? ItemBatchExpiryDate { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? UnitPrice { get; set; }

        public decimal? TotalGrossSale { get; set; }
        public decimal? TotalAmount { get; set; }

        public decimal? TaxAmount { get; set; }
        public decimal? TotalNetSale { get; set; }
        public decimal? Margin { get; set; }
        public string? MarginPercentage { get; set; }
        public string? Transporter { get; set; }
        public string? Status { get; set; }
        public int? SalePerson { get; set; }
        public string? SalePersonName { get; set; }
        public string? BillAddress { get; set; }
        public string? ShippingTo { get; set; }
    }
}
