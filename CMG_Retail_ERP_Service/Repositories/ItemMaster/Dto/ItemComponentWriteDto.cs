using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class ItemComponentWriteDto
    {


        /// <summary>
        /// -- child (general item)
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Component Item ID must be positive.")]
        [Required(ErrorMessage = "Component Item ID is required.")]
        public int ComponentItemId { get; set; }

        [Range(1, 1000000, ErrorMessage = "Required Qty must be greater than zero.")]
        [Required(ErrorMessage = "Required Qty is required.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Required Qty must have at most 2 decimal places.")]
        public decimal RequiredQty { get; set; }

        /// <summary>
        /// POSTPACK, BUNDLE, BOM
        /// </summary>

        [RegularExpression(
           "^(POSTPACK|BUNDLE|BOM)$",
           ErrorMessage = "Component Type must be one of: POSTPACK, BUNDLE, BOM."
        )]
        [Required(ErrorMessage = "Component Type is required.")]
        public string ComponentType { get; set; } = null!;

    }
}
