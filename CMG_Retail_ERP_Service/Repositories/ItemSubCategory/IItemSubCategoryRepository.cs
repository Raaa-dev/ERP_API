
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.ItemSubCategory.Dto;


namespace CMG_Retail_ERP_Service.Repositories.ItemSubCategory
{
    public interface IItemSubCategoryRepository
    {
        Task<PagedResponse<IEnumerable<ItemSubCategoryReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ItemSubCategoryFilterDto filter);
        Task<ItemSubCategoryReadDto> GetByIdAsync(int id);
        Task<ItemSubCategoryReadDto> CreateAsync(ItemSubCategoryWriteDto dto);
        Task<ItemSubCategoryReadDto> UpdateAsync(int id, ItemSubCategoryUpdateDto dto);

    }
}
