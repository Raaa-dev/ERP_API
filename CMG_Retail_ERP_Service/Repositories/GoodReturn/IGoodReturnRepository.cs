
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.GoodReturn
{
    public interface IGoodReturnRepository
    {
        Task<PagedResponse<IEnumerable<GoodReturnReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, GoodReturnFilterDto filter);
        Task<GoodReturnReadDto> GetByIdAsync(int id);
        Task<GoodReturnReadDto> CreateAsync(GoodReturnWriteDto dto);
        Task<GoodReturnReadDto> UpdateAsync(int id, GoodReturnUpdateDto dto);

        Task<GoodReturnReadDto> SubmitStatusAsync(int id, GoodReturnStatusUpdateDto dto);

        Task<GoodReturnReadDto> ApproveStatusAsync(int id, GoodReturnStatusUpdateDto dto);
        Task<GoodReturnReadDto> RejectStatusAsync(int id, GoodReturnStatusUpdateDto dto);


    }
}
