namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice
{
    internal class ImportErrorDto
    {
        public int RowNumber { get; set; }
        public string ItemCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}