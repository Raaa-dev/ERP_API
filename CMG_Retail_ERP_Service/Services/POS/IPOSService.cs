using CMG_Retail_ERP_Service.Enums;
using CMG_Retail_ERP_Service.Services.POS.Dto;

namespace CMG_Retail_ERP_Service.Services.POS;

public interface IPOSService
{
    Task<string> Login(string url, string tenant);
    POSItemSyncDto TestItem(POSItemSyncDto dto, string url, string tenant);
    Task<POSItemSyncDto?> CreateItem(POSItemSyncDto dto, string url, string tenant);
    Task<POSItemBatchSyncDto?> CreateItemBatch(POSItemBatchSyncDto dto, string url, string tenant);
    Task<POSItemSyncDto?> UpdateItem(POSItemSyncDto dto, string url, string tenant);
    Task<POSMultipleDataUpdateResponseDto?> UpdateItemsStatus((string sku, string status)[] input, string url, string tenant);
    Task<POSItemBatchSyncDto?> UpdateItemBatch(POSItemBatchSyncDto dto, string url, string tenant);
    Task<POSMultipleDataCreationResponseDto?> CreateMultipleItems(POSMultipleDataRequestDto<POSItemSyncDto> dto, string url, string tenant);
    Task<POSMultipleDataCreationResponseDto?> CreateMultipleItemBatches(POSMultipleDataRequestDto<POSItemBatchSyncDto> dto, string url, string tenant);
    Task<POSMultipleDataUpdateResponseDto?> UpdateMultipleItems(POSMultipleDataRequestDto<POSItemSyncDto> dto, string url, string tenant);
    Task<POSMultipleDataUpdateResponseDto?> UpdateMultipleItemBatches(POSMultipleDataRequestDto<POSItemBatchSyncDto> dto, string url, string tenant);
    Task<POSFilterResponseDto<POSItemSyncDto>?> FilterItems(POSItemsFilterRequestDto dto, string url, string tenant);
    Task<POSFilterResponseDto<POSItemBatchSyncDto>?> FilterItemBatches(POSITemBatchesFilterRequestDto dto, string url, string tenant);
    Task WriteError(Exception e);
    Task Sync<T>(POSSyncActions action, T data, string[]? tenants = null);
    Task Sync(POSSyncActions action, string[]? tenants = null);
}
