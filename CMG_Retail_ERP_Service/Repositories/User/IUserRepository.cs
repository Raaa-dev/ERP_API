using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Authentication.Dto;
using CMG_Retail_ERP_Service.Repositories.ImportLog.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using Microsoft.AspNetCore.Http;

namespace CMG_Retail_ERP_Service.Repositories.User
{
    public interface IUserRepository
    {
        Task<PagedResponse<IEnumerable<UserReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, UserFilterDto filter);

        Task<PagedResponse<IEnumerable<UserDeviceLogReadDto>>> GetAllUserDeviceLogAsync(string? search, PaginationFilter pageFilter, UserDeviceLogFilterDto filter);

        Task<BaseResponse<UserReadDto>> GetByIdAsync(int id);
        Task<BaseResponse<UserReadDto>> CreateAsync(UserWriteDto dto);

        Task<BaseResponse<UserReadDto>> CreateIdentityAsync(UserIdentityWriteDto dto);

        Task<BaseResponse<UserReadDto>> UpdateAsync(int id, UserUpdateDto dto);


        Task<Stream> DownloadUserSystemSampleTemplate(DateOnly dateFrom, DateOnly dateTo);

        Task<Stream> DownloadUserIdentitySampleTemplate(DateOnly dateFrom, DateOnly dateTo);

        Task<BaseResponse<string>> UploadBulkUserSystemDataAsExcel(IFormFile file);

        Task<BaseResponse<string>> UploadBulkUserIdentityDataAsExcel(IFormFile file);

        Task<BaseResponse<string>> PendingBulkUploadUserSystem(IFormFile file);

        Task<BaseResponse<ImportLogReadDto>> ApproveImportLogUserIdentity(int importLogId);

        Task<BaseResponse<string>> PendingBulkUploadUserIdentity(IFormFile file);

        Task<BaseResponse<ImportLogReadDto>> ApproveImportLogUserSystem(int importLogId);

        Task<BaseResponse<UserReadDto>> UploadSignatureAsync(int userId, IFormFile file);
    }
}   
