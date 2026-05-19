namespace CMG_Retail_ERP_Service.Repositories.Rebate.Dto
{
    public class RebateFilterDto
    {
        
        public int? CompanyId { get; set; }
        public int? StoreId { get; set; }
        public int? SupplierId { get; set; }
        public int? SupplierContractId { get; set; }
        public string? PeriodType { get; set; }
        public string? Status { get; set; } 
        public string? CreationMethod { get; set; }
        public int? DivisionId { get; set; }
        public int? RebateCodeId { get; set; }
        public int? CustomerId { get; set; }
        
        public string? InvoiceNumber { get; set; }
        public string? UploadFileName { get; set; }
        
        public DateOnly? CreatedDateStart { get; set; }
        public DateOnly? CreatedDateEnd { get; set; }
        public DateOnly? UpdatedDateStart { get; set; }
        public DateOnly? UpdatedDateEnd { get; set; }
        
        public DateOnly? ConfirmedDateStart { get; set; }
        public DateOnly? ConfirmedDateEnd { get; set; }
    }
}