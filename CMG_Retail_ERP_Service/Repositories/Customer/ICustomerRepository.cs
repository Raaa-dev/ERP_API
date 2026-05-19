using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Customer.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Customer
{
    public interface ICustomerRepository
    {
        Task<PagedResponse<IEnumerable<CustomerReadDto>>> GetAllAsync(string? search, PaginationFilter validFilter, CustomerFilterDto filter);
        Task<CustomerReadDto> GetByIdAsync(int id);
        Task<CustomerReadDto> CreateAsync(CustomerWriteDto dto);
        Task<CustomerReadDto> UpdateAsync(int id, CustomerUpdateDto dto);
    }
}
