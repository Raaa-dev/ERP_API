
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.CostChange
{
    public interface ICostChangeRepository
    {
        Task<PagedResponse<IEnumerable<CostChangeReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, CostChangeFilterDto filter);
        Task<CostChangeReadDto> GetByIdAsync(int id);
        Task<CostChangeReadDto> CreateAsync(CostChangeWriteDto dto);
        Task<CostChangeReadDto> UpdateAsync(int id, CostChangeUpdateDto dto);

        Task<CostChangeReadDto> EffectStatusAsync(int id, CostChangeStatusUpdateDto dto);


    }
}
