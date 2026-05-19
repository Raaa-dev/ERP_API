using CMG_Retail_ERP_Service.Repositories.Sales.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Sales;

public interface ISalesRepository
{
    Task<ItemStockDto[]> CheckStockAsync(string barcode, string storeCode, CancellationToken token = default);
    Task<SaveInvoicesDto> SaveInvoices(SaveInvoiceRequestDto[] invoices, CancellationToken token = default);
}
