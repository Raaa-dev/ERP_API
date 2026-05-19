
using CMG_Retail_ERP_Service.Handlers;

using CMG_Retail_ERP_Service.Repositories.DeliveryLocationMaster.Dto;


namespace CMG_Retail_ERP_Service.Repositories.DeliveryLocation
{
    public interface IDeliveryLocationRepository
    {
        Task<PagedResponse<IEnumerable<DeliveryLocationReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, DeliveryLocationFilterDto filter);
        Task<DeliveryLocationReadDto> GetByIdAsync(int id);
        Task<DeliveryLocationReadDto> CreateAsync(DeliveryLocationWriteDto dto);
        Task<DeliveryLocationReadDto> UpdateAsync(int id, DeliveryLocationUpdateDto dto);

    }
}
