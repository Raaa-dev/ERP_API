using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.UserPermission.Dto;
using CMG_Retail_ERP_Service.Repositories.UserRole.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Role
{
    public interface IItemDivisionRepository
    {
        Task<PagedResponse<IEnumerable<ItemDivisionReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ItemDivisionFilterDto filter);
        Task<ItemDivisionReadDto> GetByIdAsync(int id);
        Task<ItemDivisionReadDto> CreateAsync(ItemDivisionWriteDto dto);
        Task<ItemDivisionReadDto> UpdateAsync(int id, ItemDivisionUpdateDto dto);

    }
}
