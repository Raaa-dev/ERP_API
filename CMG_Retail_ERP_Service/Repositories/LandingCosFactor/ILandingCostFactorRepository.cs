
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.LandingCosFactor.Dto;


namespace CMG_Retail_ERP_Service.Repositories.LandingCosFactor
{
    public interface ILandingCosFactorRepository
    {
        Task<PagedResponse<IEnumerable<LandingCostFactorReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, LandingCostFactorFilterDto filter);
        Task<LandingCostFactorReadDto> GetByIdAsync(int id);
        Task<LandingCostFactorReadDto> CreateAsync(LandingCostFactorWriteDto dto);
        Task<LandingCostFactorReadDto> UpdateAsync(int id, LandingCostFactorUpdateDto dto);

    }
}
