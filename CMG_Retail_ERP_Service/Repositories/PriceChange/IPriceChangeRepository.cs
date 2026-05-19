using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.PriceChange.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.PriceChange
{
    public interface IPriceChangeRepository
    {
        Task<PagedResponse<IEnumerable<PriceChangeHeaderReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, PriceChangeHeaderFilterDto filter);
        Task<PriceChangeHeaderReadDto> GetByIdAsync(int id);
        Task<PriceChangeHeaderReadDto> CreateAsync(PriceChangeHeaderWriteDto dto);
        Task<PriceChangeHeaderReadDto> UpdateAsync(int id, PriceChangeHeaderUpdateDto dto);

        Task<PriceChangeHeaderReadDto> EffectStatusAsync(int id, PriceChangeHeaderStatus dto);
        Task<Stream> DownloadPriceChangeTemplate();
        Task<string> UploadPriceChangeExcel(int priceChangeId, IFormFile file);
    }
}
