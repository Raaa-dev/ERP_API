using System.Runtime.Serialization;

namespace CMG_Retail_ERP_Service.Enums
{
    public enum ReasonCodeGroupEnum
    {
        [EnumMember(Value = "GOODS_RECEIVING")]
        GoodsReceiving,

        [EnumMember(Value = "GOODS_RETURN")]
        GoodsReturn,

        [EnumMember(Value = "INVOICE_MATCHING")]
        InvoiceMatching,

        [EnumMember(Value = "TRANSFER")]
        Transfer,

        [EnumMember(Value = "ADJUSTMENT")]
        Adjustment,

        [EnumMember(Value = "DISPOSAL")]
        Disposal,

        [EnumMember(Value = "IMPLODE_EXPLODE")]
        ImplodeExplode,

        [EnumMember(Value = "STOCKTAKE")]
        Stocktake,

        [EnumMember(Value = "CUSTOMER_RETURN")]
        CustomerReturn,

        [EnumMember(Value = "SALES_COST")]
        SalesCost
    }
}
