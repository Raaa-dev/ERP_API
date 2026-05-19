using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.StockTakeSubmission.Dto;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.StockTakeSubmission
{
    public interface IStockTakeSubmissionRepository
    {
        Task<PagedResponse<IEnumerable<StockTakeSubmissionReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, StockTakeSubmissionFilterDto filter);
        Task<StockTakeSubmissionReadDto> GetByIdAsync(int id);
        Task<StockTakeSubmissionReadDto> CreateAsync(StockTakeSubmissionWriteDto dto);
        Task<StockTakeSubmissionReadDto> UpdateAsync(int id, StockTakeSubmissionUpdateDto dto);

        Task<Stream> DownloadStockTakeSubmissionTemplate(int divisionId, int storeId);

        Task<string> UploadStockTakeSubmissionExcel(int planId, IFormFile file);

    }
}
