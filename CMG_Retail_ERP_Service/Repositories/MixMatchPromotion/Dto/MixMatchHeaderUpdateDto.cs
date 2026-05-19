using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.MixMatchPromotion.Dto
{
    public class MixMatchHeaderUpdateDto
    {

        public int Id { get; set; }

        /// <summary>
        /// PURCHASE_AT_QUANTITY, PURCHASE_AT_AMOUNT
        /// </summary>
        [RegularExpression(
            "^(PURCHASE_AT_QUANTITY|PURCHASE_AT_AMOUNT)$",
            ErrorMessage = "Type must be one of: PURCHASE_AT_QUANTITY, PURCHASE_AT_AMOUNT."
         )]
        [Required(ErrorMessage = "Type is required.")]
        public string Type { get; set; } = null!;

        [Required(ErrorMessage = "Mix Match Name is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Mix Match Name cannot start or end with a space.")]
        [MaxLength(200, ErrorMessage = "Mix Match Name cannot exceed 200 characters.")]
        public string MixMatchName { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }


        //public bool? Mon { get; set; }

        //public bool? Tue { get; set; }

        //public bool? Wed { get; set; }

        //public bool? Thu { get; set; }

        //public bool? Fri { get; set; }

        //public bool? Sat { get; set; }

        //public bool? Sun { get; set; }

        public short Priority { get; set; }


        [Required(ErrorMessage = "Mix and Match Details is required.")]
        public List<MixMatchDetailWriteDto>? MixMatchDetails { get; set; }

        [Required(ErrorMessage = "Store Code is required.")]
        public List<MixMatchStoreMapWriteDto>? MixMatchStoreMaps { get; set; }
    }
}
