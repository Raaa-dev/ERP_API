
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.ItemDepartment.Dto;


namespace CMG_Retail_ERP_Service.Repositories.ItemDepartment
{
    public interface IItemDepartmentRepository
    {
        Task<PagedResponse<IEnumerable<ItemDepartmentReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ItemDepartmentFilterDto filter);
        Task<ItemDepartmentReadDto> GetByIdAsync(int id);
        Task<ItemDepartmentReadDto> CreateAsync(ItemDepartmentWriteDto dto);
        Task<ItemDepartmentReadDto> UpdateAsync(int id, ItemDepartmentUpdateDto dto);

    }
}
