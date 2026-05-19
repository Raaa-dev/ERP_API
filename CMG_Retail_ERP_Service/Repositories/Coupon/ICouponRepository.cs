using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Coupon.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.Coupon
{
    public interface ICouponRepository
    {
        Task<PagedResponse<IEnumerable<CouponHeaderReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, CouponHeaderFilterDto filter);
        Task<CouponHeaderReadDto> GetByIdAsync(int id);
        Task<CouponHeaderReadDto> CreateAsync(CouponHeaderWriteDto dto);
        Task<CouponHeaderReadDto> UpdateAsync(int id, CouponHeaderUpdateDto dto);

        Task<Stream> DownloadCouponTemplate();

        Task<string> UploadCouponExcel(int couponId, IFormFile file);

    }
}

