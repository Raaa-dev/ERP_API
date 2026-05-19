using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.PermissionGroup.Dto;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;

namespace CMG_Retail_ERP_Service.Repositories.PermissionGroup
{
    public interface IPermissionGroupRepository
    {
        Task<PagedResponse<IEnumerable<PermissionGroupReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, PermissionGroupFilterDto filter);
        Task<PermissionGroupReadDto> GetByIdAsync(int id);
        Task<PermissionGroupReadDto> CreateAsync(PermissionGroupWriteDto dto);
        Task<PermissionGroupReadDto> UpdateAsync(int id, PermissionGroupUpdateDto dto);
    }
}
