using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto;

namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice
{
    public interface ICustomerSpecialPriceRepository
    {
        Task<PagedResponse<IEnumerable<CustomerSpecialPriceReadDto>>>
            GetAllAsync(string? search, PaginationFilter pageFilter);

        Task<PagedResponse<IEnumerable<CustomerSpecialPriceImportLogReadDto>>>
           GetAllImportCustomerSpecialPriceAsync(string? search, PaginationFilter pageFilter);

        Task<CustomerSpecialPriceReadDto> GetByIdAsync(int id);

        Task<CustomerSpecialPriceDetailReadDto> CheckCustomerById(int cusid , int itemid);


        Task<CustomerSpecialPriceReadDto> CreateAsync(CustomerSpecialPriceWriteDto dto);

        Task<CustomerSpecialPriceReadDto> UpdateAsync(int id, CustomerSpecialPriceUpdateDto dto);

        Task UpdateStatusByBatch(CustomerSpecialPriceUpdateStatusBatchDto dto);

        //Task<CustomerSpecialPriceReadDto> CreateFromImportAsync(CustomerSpecialPriceWriteDto dto);
        Task<CustomerSpecialPriceImportResultDto> CreateFromImportAsync(
         CustomerSpecialPriceWriteDto dto, string fileName);
    }
}
