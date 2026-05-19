using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Enums;

namespace CMG_Retail_ERP_Service.Repositories.LandingCosFactor.Dto
{
    public class LandingCostFactorReadDto
    {
        public int Id { get; set; }

        public string LcfCode { get; set; } = null!;

        public string LcfDescription { get; set; } = null!;

        /// <summary>
        /// AIR_FREIGHT, LAND_FREIGHT, SEA_FREIGHT
        /// </summary>
        public string TransportType { get; set; } = null!;

        /// <summary>
        /// SOFT_GOODS, HARD_GOODS
        /// </summary>
        public string GoodsType { get; set; } = null!;

        /// <summary>
        /// FOB,CIF,C_F,EX_FACTORY,CFA,DDU,GENERAL
        /// </summary>

        public string DeliveryTerms { get; set; }  // stores C_F

        public string DeliveryTermsCode { get; set; }  // stores C_F

        public bool IsActive { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public int? CreatedByUserId { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public int? UpdatedByUserId { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        public string GlMappingCode { get; set; } = null!;
    }
}
