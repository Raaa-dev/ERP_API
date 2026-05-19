using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemGroup.Dto
{
    public class ItemGroupUpdateDto
    {
        [Required(ErrorMessage = "Item Group Name is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Item Group Name cannot start or end with a space.")]
        [MaxLength(200, ErrorMessage = "Item Group Name cannot exceed 200 characters.")]
        public string ItemGroupName { get; set; } = null!;

        [Required(ErrorMessage = "Item Group Details is required.")]
        public List<ItemGroupDetailWriteDto>? ItemGroupDetails { get; set; }
    }
}
