using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Disposal.Dto;
using CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Disposal
{
    public interface IDisposalRepository
    {
        Task<DisposalReadDto> GetByIdAsync(int id);
        Task<DisposalReadDto> CreateAsync(DisposalWriteDto dto);
        Task<DisposalReadDto> SubmitStatusAsync(int id, DisposalStatusUpdateDto dto);
        Task<DisposalReadDto> ApproveStatusAsync(int id, DisposalStatusUpdateDto dto);
        Task<DisposalReadDto> RejectStatusAsync(int id, DisposalStatusUpdateDto dto);

        Task<PagedResponse<IEnumerable<DisposalReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            DisposalFilterDto filter);

        Task<DisposalReadDto> UpdateAsync(int id, DisposalUpdateDto dto);
    }
}
