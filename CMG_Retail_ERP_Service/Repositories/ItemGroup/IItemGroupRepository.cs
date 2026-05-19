using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.ItemGroup.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.ItemGroup
{
    public interface IItemGroupRepository
    {
        Task<PagedResponse<IEnumerable<ItemGroupReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ItemGroupFilterDto filter);
        Task<ItemGroupReadDto> GetByIdAsync(int id);
        Task<ItemGroupReadDto> CreateAsync(ItemGroupWriteDto dto);
        Task<ItemGroupReadDto> UpdateAsync(int id, ItemGroupUpdateDto dto);
        Task<Stream> DownloadItemGroupTemplate();
        Task<string> UploadItemGroupExcel(int itemGroupId, IFormFile file);

    }
}
