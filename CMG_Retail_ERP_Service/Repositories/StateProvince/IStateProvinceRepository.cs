using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;
using CMG_Retail_ERP_Service.Repositories.StateProvince.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StateProvince
{
    public interface IStateProvinceRepository
    {
        Task<PagedResponse<IEnumerable<StateProvinceReadDto>>> GetAllAsync(string search, PaginationFilter validFilter, StateProvinceFilterDto filter);
        Task<StateProvinceReadDto> GetByIdAsync(int id);
        Task<StateProvinceReadDto> CreateAsync(StateProvinceWriteDto dto);
        Task<StateProvinceReadDto> UpdateAsync(int id, StateProvinceUpdateDto dto);
    }
}
