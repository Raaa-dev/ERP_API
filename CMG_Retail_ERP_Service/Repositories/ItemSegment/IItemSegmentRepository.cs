
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.ItemSegment.Dto;


namespace CMG_Retail_ERP_Service.Repositories.ItemSegment
{
    public interface IItemSegmentRepository
    {
        Task<PagedResponse<IEnumerable<ItemSegmentReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ItemSegmentFilterDto filter);
        Task<ItemSegmentReadDto> GetByIdAsync(int id);
        Task<ItemSegmentReadDto> CreateAsync(ItemSegmentWriteDto dto);
        Task<ItemSegmentReadDto> UpdateAsync(int id, ItemSegmentUpdateDto dto);

    }
}
