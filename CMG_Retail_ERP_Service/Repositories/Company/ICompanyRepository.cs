using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Company
{
    public interface ICompanyRepository
    {
        Task<PagedResponse<IEnumerable<CompanyReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter,
            CompanyFilterDto filter);

        Task<CompanyReadDto> GetByIdAsync(int id);
        Task<CompanyReadDto> CreateAsync(CompanyWriteDto dto);
        Task<CompanyReadDto> UpdateAsync(int id, CompanyUpdateDto dto);
    }
}
