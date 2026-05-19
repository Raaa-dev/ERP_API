using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;

using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Translate.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ApprovalLog
{
    public interface ITranslateRepository
    {
        Task<PagedResponse<IEnumerable<TranslateReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter);
        Task<BaseResponse<TranslateReadDto>> GetByIdAsync(int id);

        Task<BaseResponse<TranslateReadDto>> CreateAsync(TranslateWriteDto dto);

        

    }
}
