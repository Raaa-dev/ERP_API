using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill
{
    public interface IMixMatchTotalBillRepository
    {
        Task<PagedResponse<IEnumerable<MixMatchBillHeaderReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, MixMatchBillHeaderFilterDto filter);
        Task<MixMatchBillHeaderReadDto> GetByIdAsync(int id);
        Task<MixMatchBillHeaderReadDto> CreateAsync(MixMatchBillHeaderWriteDto dto);
        Task<MixMatchBillHeaderReadDto> UpdateAsync(int id, MixMatchBillHeaderUpdateDto dto);
        Task<MixMatchBillHeaderReadDto> EffectStatusAsync(int id, MixMatchBillHeaderStatusDto dto);


    }
}
