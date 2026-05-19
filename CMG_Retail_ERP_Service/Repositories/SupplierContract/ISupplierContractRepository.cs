
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;


namespace CMG_Retail_ERP_Service.Repositories.SupplierContract
{
    public interface ISupplierContractRepository
    {
        Task<PagedResponse<IEnumerable<SupplierContractReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, SupplierContractFilterDto filter);
        Task<SupplierContractReadDto> GetByIdAsync(int id);
        Task<SupplierContractReadDto> CreateAsync(SupplierContractWriteDto dto);
        Task<SupplierContractReadDto> UpdateAsync(int id, SupplierContractUpdateDto dto);

    }
}
