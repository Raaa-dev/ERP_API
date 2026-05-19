using CMG_Retail_ERP_Service.Handlers;

using CMG_Retail_ERP_Service.Repositories.PromotionGroup.Dto;


namespace CMG_Retail_ERP_Service.Repositories.PromotionGroup
{
    public interface IPromotionGroupRepository
    {
        Task<PagedResponse<IEnumerable<PromotionGroupReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, PromotionGroupFilterDto filter);
        Task<PromotionGroupReadDto> GetByIdAsync(int id);
        Task<PromotionGroupReadDto> CreateAsync(PromotionGroupWriteDto dto);
        Task<PromotionGroupReadDto> UpdateAsync(int id, PromotionGroupUpdateDto dto);

    }
}

