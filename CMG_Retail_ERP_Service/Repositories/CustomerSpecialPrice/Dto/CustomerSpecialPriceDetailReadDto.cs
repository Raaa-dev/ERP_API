namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto
{
    public class CustomerSpecialPriceDetailReadDto
    {
        public int Id { get; set; }

        public int CustomerSpecialPriceId { get; set; }

        public int ItemStoreMapId { get; set; }

        public string ItemCode { get; set; } = null!;

        public int? ItemId { get; set; }
        public string ItemDescription { get; set; } = null!;
        public string Uom { get; set; } = null!;

        public decimal CurrentPrice { get; set; }
        public decimal NewPrice { get; set; }

        public decimal Margin =>
            CurrentPrice == 0
                ? 0
                : Math.Round(
                    ((CurrentPrice - NewPrice) / CurrentPrice) * 100, 2);
    }
}