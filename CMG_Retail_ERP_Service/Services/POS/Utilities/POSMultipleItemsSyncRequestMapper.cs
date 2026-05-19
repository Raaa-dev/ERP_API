using CMG_Retail_ERP_Service.Services.POS.Dto;

namespace CMG_Retail_ERP_Service.Services.POS.Utilities;

public class POSMultipleItemsSyncRequestMapper : POSSyncMapper<object, POSMultipleDataRequestDto<POSItemSyncDto>>
{
    public override POSMultipleDataRequestDto<POSItemSyncDto> MapSetup(object input)
    {
        throw new NotImplementedException();
    }
}
