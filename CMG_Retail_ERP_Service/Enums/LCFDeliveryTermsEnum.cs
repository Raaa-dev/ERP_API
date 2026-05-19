using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Enums
{
    public enum LCFDeliveryTermsEnum
    {
        [Description("FOB")]
        FOB,

        [Description("CIF")]
        CIF,

        [Description("C&F")]
        C_F,

        [Description("EX_FACTORY")]
        EX_FACTORY,

        [Description("CFA")]
        CFA,

        [Description("DDU")]
        DDU,

        [Description("GENERAL")]
        GENERAL
    }

}
