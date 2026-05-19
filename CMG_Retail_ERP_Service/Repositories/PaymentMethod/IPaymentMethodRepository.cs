
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.PaymentMethod.Dto;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;


namespace CMG_Retail_ERP_Service.Repositories.PaymentMethod
{
    public interface IPaymentMethodRepository
    {
        Task<PagedResponse<IEnumerable<PaymentMethodReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, PaymentMethodFilterDto filter);
        Task<PaymentMethodReadDto> GetByIdAsync(int id);
        Task<PaymentMethodReadDto> CreateAsync(PaymentMethodWriteDto dto);
        Task<PaymentMethodReadDto> UpdateAsync(int id, PaymentMethodUpdateDto dto);

    }
}
