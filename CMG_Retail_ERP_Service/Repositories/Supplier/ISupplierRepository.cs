
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;


namespace CMG_Retail_ERP_Service.Repositories.Supplier
{
    public interface ISupplierRepository
    {
        Task<PagedResponse<IEnumerable<SupplierReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, SupplierFilterDto filter);
        Task<SupplierReadDto> GetByIdAsync(int id);
        Task<SupplierReadDto> CreateAsync(SupplierWriteDto dto);
        Task<SupplierReadDto> UpdateAsync(int id, SupplierUpdateDto dto);

    }
}
