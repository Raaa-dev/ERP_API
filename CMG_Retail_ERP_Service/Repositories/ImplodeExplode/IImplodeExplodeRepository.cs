
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.ImplodeExplode.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.ImplodeExplode
{
    public interface IImplodeExplodeRepository
    {
        Task<PagedResponse<IEnumerable<ImplodeExplodeReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ImplodeExplodeFilterDto filter);
        Task<ImplodeExplodeReadDto> GetByIdAsync(int id);
        Task<ImplodeExplodeReadDto> CreateAsync(ImplodeExplodeWriteDto dto);

        Task<ImplodeExplodeReadDto> UpdateAsync(int id, ImplodeExplodeUpdateDto dto);

        Task<ImplodeExplodeReadDto> ImplodeStatusAsync(int id, ImplodeExplodeUpdateStatusDto dto);

        Task<ImplodeExplodeReadDto> ExplodeStatusAsync(int id, ImplodeExplodeUpdateStatusDto dto);

    }
}
