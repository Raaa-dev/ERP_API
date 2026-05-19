using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.StoreTransfer.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Transfer
{
    public interface IStoreTransferRepository
    {
        Task<PagedResponse<IEnumerable<StoreTransferReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            StoreTransferFilterDto filter);

        Task<StoreTransferReadDto> GetByIdAsync(int id);
        Task<StoreTransferReadDto> CreateAsync(StoreTransferWriteDto dto);
        Task<StoreTransferReadDto> UpdateAsync(int id, StoreTransferUpdateDto dto);
        Task<StoreTransferReadDto> SubmitStatusAsync(int id, StoreTransferStatusUpdateDto dto);
        Task<StoreTransferReadDto> ApproveStatusAsync(int id, StoreTransferStatusUpdateDto dto);
        Task<StoreTransferReadDto> RejectStatusAsync(int id, StoreTransferStatusUpdateDto dto);
    }
}