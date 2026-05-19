using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.StockTakeAdjustment.Dto;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.StockTakeAdjustment
{
    public interface IStockTakeAdjustmentRepository
    {
        Task<PagedResponse<IEnumerable<StockTakeAdjustmentReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, StockTakeAdjustmentFilterDto filter);
        Task<StockTakeAdjustmentReadDto> GetByIdAsync(int id);
        Task<StockTakeAdjustmentReadDto> CreateAsync(StockTakeAdjustmentWriteDto dto);
        Task<StockTakeAdjustmentReadDto> UpdateAsync(int id, StockTakeAdjustmentUpdateDto dto);

        Task<Stream> DownloadStockTakeAdjustmentTemplate(int divisionId, int storeId);

        Task<string> UploadStockTakeAdjustmentExcel(int planId, IFormFile file);

    }
}
