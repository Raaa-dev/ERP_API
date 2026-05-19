using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.StoreTransferVariance.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StoreTransferVariance
{
    public interface IStoreTransferVarianceRepository
    {
        Task<PagedResponse<IEnumerable<StoreTransferVarianceReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            StoreTransferVarianceFilterDto filter);

        Task<StoreTransferVarianceReadDto> GetByIdAsync(int id);
        Task<StoreTransferVarianceReadDto> UpdateAsync(int id, StoreTransferVarianceUpdateDto dto);
        Task<StoreTransferVarianceReadDto> UpdateStatusAsync(int id, StoreTransferVarianceStatusUpdateDto dto);
    }
}