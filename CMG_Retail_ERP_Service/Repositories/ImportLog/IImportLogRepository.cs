using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.ImportLog.Dto;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;
using CMG_Retail_ERP_Service.Repositories.UserPermission.Dto;
using CMG_Retail_ERP_Service.Repositories.UserRole.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Role
{
    public interface IImportLogRepository
    {
        Task<PagedResponse<IEnumerable<ImportLogReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ImportLogFilterDto filter);
        Task<ImportLogReadDto> GetByIdAsync(int id);

        Task<BaseResponse<ImportLogReadDto>> RejectImportLog(int importLogId, string reason);


    }
}
