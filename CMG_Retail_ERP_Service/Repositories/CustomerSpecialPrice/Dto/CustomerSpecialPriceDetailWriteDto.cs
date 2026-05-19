namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto
{
    public class CustomerSpecialPriceDetailWriteDto
    {
        public int ItemStoreId { get; set; }
        
        
        public string? ItemCode { get; set; }
        public decimal NewPrice { get; set; }
        public decimal CurrentPrice { get; set; }
    }
}
