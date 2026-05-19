using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Enums;

namespace CMG_Retail_ERP_Service.Repositories.LandingCosFactor.Dto
{
    public class LandingCostFactorWriteDto
    {

        [Required(ErrorMessage = "Lcf Description is required.")]
        [StringLength(150, ErrorMessage = "Lcf Description must not exceed 150 characters.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Lcf Description cannot start or end with a space.")]
        public string LcfDescription { get; set; } = null!;

        [Required(ErrorMessage = "Gl Mapping Code is required.")]
        [StringLength(150, ErrorMessage = "Gl Mapping Code must not exceed 30 characters.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Gl Mapping Code cannot start or end with a space.")]
        public string GlMappingCode { get; set; } = null!;

        /// <summary>
        /// AIR_FREIGHT, LAND_FREIGHT, SEA_FREIGHT
        /// </summary>
        [RegularExpression(
        "^(AIR_FREIGHT|LAND_FREIGHT|SEA_FREIGHT)$",
        ErrorMessage = "Transport Type must be either AIR_FREIGHT, LAND_FREIGHT or SEA_FREIGHT."
        )]
        [Required(ErrorMessage = "Tax Type is required.")]
        public string TransportType { get; set; } = null!;

        /// <summary>
        /// SOFT_GOODS, HARD_GOODS
        /// </summary>
        [RegularExpression(
        "^(SOFT_GOODS|HARD_GOODS)$",
        ErrorMessage = "Goods Type must be either SOFT_GOODS or HARD_GOODS."
        )]
        [Required(ErrorMessage = "Goods Type is required.")]
        public string GoodsType { get; set; } = null!;

        /// <summary>
        /// FOB,CIF,C_F,EX_FACTORY,CFA,DDU,GENERAL
        /// </summary>
        [Required(ErrorMessage = "Delivery Terms is required.")]
        [RegularExpression(
        "^(FOB|CIF|C_F|EX_FACTORY|CFA|DDU|GENERAL)$",
        ErrorMessage = "Delivery Terms must be either FOB,CIF,C_F,EX_FACTORY,CFA,DDU,GENERAL."
        )]
        //[EnumDataType(typeof(LCFDeliveryTermsEnum), ErrorMessage = "Delivery Terms must be either FOB,CIF,C_F,EX_FACTORY,CFA,DDU,GENERAL.")]
        public string DeliveryTerms { get; set; } = null!;

        public bool? IsActive { get; set; } = true;



    }
}
