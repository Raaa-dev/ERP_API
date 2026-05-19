using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Voucher.Dto;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.Voucher
{
    public interface IVoucherRepository
    {
        Task<PagedResponse<IEnumerable<VoucherHeaderReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, VoucherHeaderFilterDto filter);
        Task<VoucherHeaderReadDto> GetByIdAsync(int id);
        Task<VoucherHeaderReadDto> CreateAsync(VoucherHeaderWriteDto dto);
        Task<VoucherHeaderReadDto> UpdateAsync(int id, VoucherHeaderUpdateDto dto);

        Task<Stream> DownloadVoucherTemplate();

        Task<string> UploadVoucherExcel(int voucherId, IFormFile file);

    }
}

