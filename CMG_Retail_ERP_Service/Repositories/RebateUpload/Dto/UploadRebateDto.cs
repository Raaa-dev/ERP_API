namespace CMG_Retail_ERP_Service.Repositories.RebateUpload.Dto
{
    public class UploadRebateDto
    {
        public string? SupplierCode { get; set; }
        public string? SupplierContractCode { get; set; }
        public string? StoreCode { get; set; }
        public string? RebateCode { get; set; }
        public string? RebatePeriodType { get; set; } 
        public string? Period { get; set; } 
        public string? ItemGroup { get; set; }
        public decimal? NetPurchase { get; set; }
        public decimal? RebateAmountWithoutTax { get; set; }
        public string? RefInvoiceNumber { get; set; }
    }

    public class UploadRebateErrorDto
    {
        public int RowNumber { get; set; }
        public UploadRebateDto Upload { get; set; } = new();
        public string ErrorMessage { get; set; } = string.Empty;
    }
}