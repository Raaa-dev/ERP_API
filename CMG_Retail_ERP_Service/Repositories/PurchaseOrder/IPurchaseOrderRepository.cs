
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.PurchaseOrder.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.PurchaseOrder
{
    public interface IPurchaseOrderRepository
    {
        Task<PagedResponse<IEnumerable<PurchaseOrderReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, PurchaseOrderFilterDto filter);
        Task<PurchaseOrderReadDto> GetByIdAsync(int id);
        Task<PurchaseOrderReadDto> UpdateAsync(int id, PurchaseOrderUpdateDto dto);

        Task<PurchaseOrderReadDto> RequestForApprovalStatusAsync(int id, PurchaseOrderStatusUpdateDto dto);

        Task<PurchaseOrderReadDto> ReleasedStatusAsync(int id, PurchaseOrderStatusUpdateDto dto);
        Task<PurchaseOrderReadDto> RejectStatusAsync(int id, PurchaseOrderStatusUpdateDto dto);


    }
}
