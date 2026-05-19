
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Brand.Dto;
using CMG_Retail_ERP_Service.Repositories.UOM.Dto;


namespace CMG_Retail_ERP_Service.Repositories.UOM
{
    public interface IUOMRepository
    {
        Task<PagedResponse<IEnumerable<UOMReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, UOMFilterDto filter);
        Task<UOMReadDto> GetByIdAsync(int id);
        Task<UOMReadDto> CreateAsync(UOMWriteDto dto);
        Task<UOMReadDto> UpdateAsync(int id, UOMUpdateDto dto);

    }
}
