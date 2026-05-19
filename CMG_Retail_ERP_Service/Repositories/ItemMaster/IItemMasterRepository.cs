
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.ItemMaster
{
    public interface IItemMasterRepository
    {
        Task<PagedResponse<IEnumerable<ItemMasterReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ItemMasterFilterDto filter);

        Task<PagedResponse<IEnumerable<ItemMasterReadDto>>> GetAllItemAsync(string? search, PaginationFilter pageFilter, ItemMasterFilterDto filter);

        Task<PagedResponse<IEnumerable<ItemMasterReadDto>>> GetAllBySupplierAsync(string? search, PaginationFilter pageFilter, ItemMasterFilterDto filter);

        Task<PagedResponse<IEnumerable<ItemMasterReadDto>>> GetAllByDivisionAsync(string? search, PaginationFilter pageFilter, ItemMasterFilterDto filter);

        Task<ItemMasterReadDto> GetByIdAsync(int id);
        Task<ItemMasterReadDto> CreateAsync(ItemMasterWriteDto dto);
        Task<ItemMasterReadDto> UpdateAsync(int id, ItemMasterUpdateDto dto);
        Task<bool> PosSyncStatusAsync(string storeCode, string[] itemCodes, CancellationToken token = default);

        Task<InventoryStockBalanceReadDto> GetInventoryStockBalance(int ItemId , string BatchNumber);
        Task<ItemImageReadDto> CreateItemImageAsync(ItemImageWriteDto dto);

        Task<PagedResponse<IEnumerable<ItemImageReadDto>>> GetAllItemImageAsync(string? search, PaginationFilter pageFilter, ItemImageFilterDto filter);

        Task<BaseResponse<string>> DeleteItemImageAsync(List<int> itemImageId);

        Task<BaseResponse<string>> UpdateStatusAsync(ItemStatusUpdateDto dto);

        Task<PagedResponse<IEnumerable<InventoryBatchReadDto>>> GetAllInventoryBatchAsync(string? search, PaginationFilter pageFilter, InventoryBatchFilterDto filter);



        //Task QueueCreateAsync(ItemMasterWriteDto dto);
        //Task ValidateCreateForQueueAsync(ItemMasterWriteDto dto);


    }
}
