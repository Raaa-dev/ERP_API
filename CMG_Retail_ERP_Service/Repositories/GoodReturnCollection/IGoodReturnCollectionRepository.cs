
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.GoodReturnCollection.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.GoodReturnCollection
{
    public interface IGoodReturnCollectionRepository
    {
        Task<PagedResponse<IEnumerable<GoodReturnCollectionReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, GoodReturnCollectionFilterDto filter);
        Task<GoodReturnCollectionReadDto> GetByIdAsync(int id);
        Task<GoodReturnCollectionReadDto> CreateAsync(GoodReturnCollectionWriteDto dto);
        Task<GoodReturnCollectionReadDto> UpdateAsync(int id, GoodReturnCollectionUpdateDto dto);

        Task<GoodReturnCollectionReadDto> UpdateStatusAsync(int id, GoodReturnCollectionStatusUpdateDto dto);



    }
}
