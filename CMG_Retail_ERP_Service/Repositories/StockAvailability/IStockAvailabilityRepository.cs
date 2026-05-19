using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.StockAvailability.Dto;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.StockAvailability
{
    public interface IStockAvailabilityRepository
    {
        Task<PagedResponse<IEnumerable<InventoryStockBalanceReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, InventoryStockBalanceFilterDto filter);
        Task<InventoryStockBalanceReadDto> GetByIdAsync(int itemId, int storeId, long? batchId);

    }
}
