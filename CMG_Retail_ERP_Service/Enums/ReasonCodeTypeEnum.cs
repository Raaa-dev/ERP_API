using System.Runtime.Serialization;

namespace CMG_Retail_ERP_Service.Enums
{
    public enum ReasonCodeTypeEnum
    {
        [EnumMember(Value = "ADJUSTMENT_BY_QUANTITY_AND_COST")]
        AdjustmentByQuantityAndCost,

        [EnumMember(Value = "ADJUSTMENT_BY_COST")]
        AdjustmentByCost,

        [EnumMember(Value = "ADJUSTMENT_BY_QUANTITY")]
        AdjustmentByQuantity
    }
}
