using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.StockTakePlan.Dto;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.StockTakePlan
{
    public interface IStockTakePlanRepository
    {
        Task<PagedResponse<IEnumerable<StockTakePlanReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, StockTakePlanFilterDto filter);
        Task<StockTakePlanReadDto> GetByIdAsync(int id);
        Task<StockTakePlanReadDto> CreateAsync(StockTakePlanWriteDto dto);
        Task<StockTakePlanReadDto> UpdateAsync(int id, StockTakePlanUpdateDto dto);

        Task<StockTakePlanReadDto> ExecuteStatusAsync(int id, StockTakePlanStatusDto dto);

        Task<StockTakePlanReadDto> ConfirmStatusAsync(int id, StockTakePlanStatusDto dto);


    }
}
