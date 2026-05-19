
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.ItemCategory.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDepartment.Dto;


namespace CMG_Retail_ERP_Service.Repositories.ItemDepartment
{
    public interface IItemCategoryRepository
    {
        Task<PagedResponse<IEnumerable<ItemCategoryReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ItemCategoryFilterDto filter);
        Task<ItemCategoryReadDto> GetByIdAsync(int id);
        Task<ItemCategoryReadDto> CreateAsync(ItemCategoryWriteDto dto);
        Task<ItemCategoryReadDto> UpdateAsync(int id, ItemCategoryUpdateDto dto);

    }
}
