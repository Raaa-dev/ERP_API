
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Brand.Dto;


namespace CMG_Retail_ERP_Service.Repositories.Brand
{
    public interface IBrandRepository
    {
        Task<PagedResponse<IEnumerable<BrandReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, BrandFilterDto filter);
        Task<BrandReadDto> GetByIdAsync(int id);
        Task<BrandReadDto> CreateAsync(BrandWriteDto dto);
        Task<BrandReadDto> UpdateAsync(int id, BrandUpdateDto dto);

    }
}
