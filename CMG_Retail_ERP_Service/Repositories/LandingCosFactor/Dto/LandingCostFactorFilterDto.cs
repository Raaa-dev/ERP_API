using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.LandingCosFactor.Dto
{
    public class LandingCostFactorFilterDto
    {
        /// <summary>
        /// AIR_FREIGHT, LAND_FREIGHT, SEA_FREIGHT
        /// </summary>
        public string? TransportType { get; set; } 

        /// <summary>
        /// SOFT_GOODS, HARD_GOODS
        /// </summary>
        public string? GoodsType { get; set; }

        /// <summary>
        /// FOB,CIF,C_F,EX_FACTORY,CFA,DDU,GENERAL
        /// </summary>
        public string? DeliveryTerms { get; set; } 

        public bool? IsActive { get; set; }
    }
}
