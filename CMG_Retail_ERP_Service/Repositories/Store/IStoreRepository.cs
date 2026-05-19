using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.StoreGroup.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Store
{
    public interface IStoreRepository
    {
        Task<PagedResponse<IEnumerable<StoreReadDto>>> GetAllAsync(string search, PaginationFilter validFilter, StoreFilterDto filter);
        Task<StoreReadDto> GetByIdAsync(int id);

        Task<StoreReadDto> CreateAsync(StoreWriteDto dto);
        Task<StoreReadDto> UpdateAsync(int id, StoreUpdateDto dto);
    }
}
