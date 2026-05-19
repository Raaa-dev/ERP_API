
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.GoodReceiving
{
    public interface IGoodReceivingRepository
    {
        Task<PagedResponse<IEnumerable<GoodReceivingReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, GoodReceivingFilterDto filter);
        Task<GoodReceivingReadDto> GetByIdAsync(int id);
        Task<GoodReceivingReadDto> CreateAsync(GoodReceivingWriteDto dto);
        Task<GoodReceivingReadDto> UpdateAsync(int id, GoodReceivingUpdateDto dto);
        Task<GoodReceivingReadDto> SubmitStatusAsync(int id, GoodReceivingUpdateStatusDto dto);
        Task<GoodReceivingReadDto> ApproveStatusAsync(int id, GoodReceivingUpdateStatusDto dto);
        Task<GoodReceivingReadDto> RejectStatusAsync(int id, GoodReceivingUpdateStatusDto dto);


    }
}
