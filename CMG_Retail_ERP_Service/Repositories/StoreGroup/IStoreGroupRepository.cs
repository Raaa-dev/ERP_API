using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.StoreGroup.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StoreGroup
{
    public interface IStoreGroupRepository
    {
        Task<PagedResponse<IEnumerable<StoreGroupReadDto>>> GetAllAsync(string search, PaginationFilter validFilter, StoreGroupFilterDto filter);
        Task<StoreGroupReadDto> GetByIdAsync(int id);
        Task<StoreGroupReadDto> CreateAsync(StoreGroupWriteDto dto);
        Task<StoreGroupReadDto> UpdateAsync(int id, StoreGroupUpdateDto dto);
    }
}
