namespace CMG_Retail_ERP_Service.Repositories.Sales.Dto;

public class SaveInvoicesDto
{
    public List<FailedInvoiceDto> FailedInvoices { get; set; } = [];
}
public class FailedInvoiceDto
{
    public required string InvoiceNumber { get; set; }
    public required string Reason { get; set; }
}
