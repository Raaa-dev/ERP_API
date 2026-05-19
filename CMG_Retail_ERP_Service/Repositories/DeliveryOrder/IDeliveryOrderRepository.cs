using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Repositories.DeliveryOrder.Dto;

namespace CMG_Retail_ERP_Service.Repositories.DeliveryOrder;

public interface IDeliveryOrderRepository
{
    Task<PagedResponse<IEnumerable<DeliveryOrderReadDto>>> GetAllAsync(
        string? search,
        PaginationFilter pageFilter,
        DeliveryOrderFilterDto filter);
    Task<DeliveryOrderReadDto> GetByIdAsync(int id);
    Task<DeliveryOrderReadDto> CreateFromSalesOrderAsync(int salesOrderId);
    Task<DeliveryOrderReadDto> CreateAsync(DeliveryOrderCreateDto dto);
    Task<DeliveryOrderReadDto> UpdateAsync(int id, DeliveryOrderUpdateDto dto);
    Task<DeliveryOrderReadDto> ConfirmAsync(int id, DeliveryOrderStatusUpdateDto dto);
    Task<DeliveryOrderReadDto> CancelAsync(int id, DeliveryOrderStatusUpdateDto dto);
    Task<IEnumerable<SelectedSaleOrderReadDto>> GetAllSaleOrderAsync();
    
    Task<IEnumerable<DeliveryOrderReadDto>> GetBySaleOrderIdAsync(int id);
}