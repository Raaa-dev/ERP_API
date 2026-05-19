using CMG_Retail_ERP_Service.Services.POS.Dto;

namespace CMG_Retail_ERP_Service.Services.POS.Utilities;

public class POSMultipleItemBatchesSyncRequestMapper : POSSyncMapper<object, POSMultipleDataRequestDto<POSItemBatchSyncDto>>
{
    public override POSMultipleDataRequestDto<POSItemBatchSyncDto> MapSetup(object input)
    {
        throw new NotImplementedException();
    }
}
