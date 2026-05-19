using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.StoreTransferVerifyIn.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StoreTransferVerifyIn
{
    public interface IStoreTransferVerifyInRepository
    {
        Task<PagedResponse<IEnumerable<StoreTransferVerifyInReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            StoreTransferVerifyInFilterDto filter);

        Task<StoreTransferVerifyInReadDto> GetByIdAsync(int id);
        Task<StoreTransferVerifyInReadDto> CreateAsync(StoreTransferVerifyInWriteDto dto);
        Task<StoreTransferVerifyInReadDto> UpdateAsync(int id, StoreTransferVerifyInUpdateDto dto);
        Task<StoreTransferVerifyInReadDto> UpdateStatusAsync(int id, StoreTransferVerifyInStatusUpdateDto dto);
    }
}