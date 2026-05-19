namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto
{
    public class CustomerSpecialPriceDetailUpdateDto
    {
        public int Id { get; set; }

        public int ItemId { get; set; }
        public int ItemStoreId { get; set; }
        public decimal NewPrice { get; set; }
        public decimal CurrentPrice { get; set; }
    }
}
