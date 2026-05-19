using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemGroup.Dto
{
    public class ItemGroupDetailWriteDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Item ID must be positive.")]
        [Required(ErrorMessage = "Item ID is required.")]

        public int ItemId { get; set; }

    }
}
