using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Enums
{
    public enum NotificationSubType
    {
        [Description("Gate-Input")]
        GateInput,
        [Description("Weight-In")]
        WeightIn,
        [Description("Loading-Goods")]
        LoadingGoods,
        [Description("Form-Truck-Out")]
        FormTruckOut,
        [Description("Unloading-Goods")]
        UnloadingGoods,
        [Description("Document-Number")]
        DocumentNumber,
        [Description("Weight-Out")]
        WeightOut,
        [Description("Reorder")]
        Reorder
    }
}
