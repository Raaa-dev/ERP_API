using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.CheckingDevice.Dto;
using CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto;
using CMG_Retail_ERP_Service.Repositories.FileLocation.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;
using Microsoft.AspNetCore.Http;

namespace CMG_Retail_ERP_Service.Repositories.DeviceToken
{
    public interface IFileLocationRepository
    {
        Task<PagedResponse<IEnumerable<FileLocationReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, FileLocationFilterDto filter);
        Task<BaseResponse<FileLocationReadDto>> GetByIdAsync(int id);
        Task<BaseResponse<List<FileLocationReadDto>>> CreateAsync(FileLocationWriteDto dto);

        Task<BaseResponse<string>> DeleteAsync(int id);

    }
}
