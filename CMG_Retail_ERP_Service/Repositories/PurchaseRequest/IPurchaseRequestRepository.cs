
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.PurchaseRequest
{
    public interface IPurchaseRequestRepository
    {
        Task<PagedResponse<IEnumerable<PurchaseRequestReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, PurchaseRequestFilterDto filter);
        Task<PurchaseRequestReadDto> GetByIdAsync(int id);
        Task<PurchaseRequestReadDto> CreateAsync(PurchaseRequestWriteDto dto);
        Task<PurchaseRequestReadDto> UpdateAsync(int id, PurchaseRequestUpdateDto dto);

        Task<PurchaseRequestReadDto> SubmitStatusAsync(int id, PurchaseRequestStatusUpdateDto dto);

        Task<PurchaseRequestReadDto> ApproveStatusAsync(int id, PurchaseRequestStatusUpdateDto dto);
        Task<PurchaseRequestReadDto> RejectStatusAsync(int id, PurchaseRequestStatusUpdateDto dto);


    }
}
