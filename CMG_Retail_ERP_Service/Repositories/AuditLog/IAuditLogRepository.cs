
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.AuditLog.Dto;


namespace CMG_Retail_ERP_Service.Repositories.AuditLog
{
    public interface IAuditLogRepository
    {
        Task<PagedResponse<IEnumerable<AuditLogGroupedDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, AuditLogFilterDto filter);
        Task<AuditLogReadDto> GetByIdAsync(int id);


    }
}
