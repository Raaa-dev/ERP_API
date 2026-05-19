using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto;

namespace CMG_Retail_ERP_Service.Repositories.GoodReturnCollection.Dto
{
    public class GoodReturnCollectionWriteDto
    {
        /// <summary>
        /// A GRN can only be collected once.
        /// </summary>
        /// 
        [Range(1, int.MaxValue, ErrorMessage = "Good Return ID must be positive.")]
        [Required(ErrorMessage = "Good Return ID is required.")]
        public int GoodReturnId { get; set; }

        [RegularExpression(
           "^(COLLECT|EXCHANGE)$",
           ErrorMessage = "Collection Method must be one of: COLLECT, EXCHANGE."
        )]
        [Required(ErrorMessage = "Collect Method is required.")]
        public string CollectMethod { get; set; } = null!;


        [Required(ErrorMessage = "Good Return Collection Details is required.")]
        public List<GoodReturnCollectionDetailWriteDto>? GoodsReturnCollectionDetails { get; set; }

    }
}
