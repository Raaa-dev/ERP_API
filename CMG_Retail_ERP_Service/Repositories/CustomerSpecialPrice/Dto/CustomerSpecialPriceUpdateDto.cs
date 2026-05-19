namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto
{
    public class CustomerSpecialPriceUpdateDto
    {
        public bool IsActive { get; set; }

        public List<CustomerSpecialPriceDetailUpdateDto> Items { get; set; }
            = new();

    }
}
