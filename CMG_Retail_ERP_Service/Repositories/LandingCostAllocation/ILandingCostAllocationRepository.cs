
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.LandingCostAllocation.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;
using static CMG_Retail_ERP_Service.Repositories.LandingCostAllocation.Report.Dto.LandingCostAllocationReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.StockTakeAuditReportDto;


namespace CMG_Retail_ERP_Service.Repositories.LandingCostAllocation
{
    public interface ILandingCostAllocationRepository
    {
        Task<PagedResponse<IEnumerable<LandingCostAllocationReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, LandingCostAllocationFilterDto filter);
        Task<LandingCostAllocationReadDto> GetByIdAsync(int id);
        Task<LandingCostAllocationReadDto> CreateAsync(LandingCostAllocationWriteDto dto);
        Task<LandingCostAllocationReadDto> UpdateAsync(int id, LandingCostAllocationUpdateDto dto);
        Task<LandingCostAllocationReadDto> SubmitStatusAsync(int id, LandingCostAllocationStatusDto dto);
        Task<LandingCostAllocationReadDto> ApproveStatusAsync(int id, LandingCostAllocationStatusDto dto);
        Task<LandingCostAllocationReadDto> RejectStatusAsync(int id, LandingCostAllocationStatusDto dto);

        Task<List<LandingCostAllocationReportExcelModel>> LandingCostAllocationReportPreviewAsync(LandingCostAllocationReportFilterModel filter);
        Task<Stream> LandingCostAllocationReportAsync(LandingCostAllocationReportFilterModel filter);
    }
}
