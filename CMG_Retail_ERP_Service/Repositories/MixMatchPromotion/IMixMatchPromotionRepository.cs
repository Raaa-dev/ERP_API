using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.MixMatchPromotion.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.MixMatchPromotion
{
    public interface IMixMatchPromotionRepository
    {
        Task<PagedResponse<IEnumerable<MixMatchHeaderReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, MixMatchHeaderFilterDto filter);
        Task<MixMatchHeaderReadDto> GetByIdAsync(int id);
        Task<MixMatchHeaderReadDto> CreateAsync(MixMatchHeaderWriteDto dto);
        Task<MixMatchHeaderReadDto> UpdateAsync(int id, MixMatchHeaderUpdateDto dto);
        Task<MixMatchHeaderReadDto> EffectStatusAsync(int id, MixMatchHeaderStatusDto dto);


    }
}
