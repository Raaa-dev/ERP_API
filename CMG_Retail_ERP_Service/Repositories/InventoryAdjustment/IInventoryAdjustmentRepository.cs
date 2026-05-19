


using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.InventoryAdjustment.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.InventoryAdjustment
{
    public interface IInventoryAdjustmentRepository
    {
        Task<PagedResponse<IEnumerable<InventoryAdjustmentReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, InventoryAdjustmentFilterDto filter);
        Task<InventoryAdjustmentReadDto> GetByIdAsync(int id);
        Task<InventoryAdjustmentReadDto> CreateAsync(InventoryAdjustmentWriteDto dto);
        Task<InventoryAdjustmentReadDto> UpdateAsync(int id, InventoryAdjustmentUpdateDto dto);

        Task<InventoryAdjustmentReadDto> SubmitStatusAsync(int id, InventoryAdjustmentStatusDto dto);

        Task<InventoryAdjustmentReadDto> ApproveStatusAsync(int id, InventoryAdjustmentStatusDto dto);

        Task<InventoryAdjustmentReadDto> RejectStatusAsync(int id, InventoryAdjustmentStatusDto dto);


    }
}
