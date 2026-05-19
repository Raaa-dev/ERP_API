using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.ImportLog.Dto;
using CMG_Retail_ERP_Service.Repositories.RebateUpload.Dto;
using Microsoft.AspNetCore.Http;

namespace CMG_Retail_ERP_Service.Repositories.RebateUpload
{
    public interface IRebateUploadRepository
    {
        Task<PagedResponse<IEnumerable<ImportLogReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            RebateUploadFilterDto filter);

        Task<Stream> DownloadTemplate();
        Task<string> UploadRebateExcel( IFormFile file);
        Task<(Stream Stream, string FileName)> DownloadSuccessFile(int importLogId);
        Task<(Stream Stream, string FileName)> DownloadErrorFile(int importLogId);
    }
}