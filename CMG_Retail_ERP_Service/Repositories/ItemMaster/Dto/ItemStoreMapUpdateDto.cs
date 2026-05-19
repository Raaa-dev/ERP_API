using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class ItemStoreMapUpdateDto
    {


        [Range(1, int.MaxValue, ErrorMessage = "Store ID must be positive.")]
        [Required(ErrorMessage = "Store ID is required.")]
        public int StoreId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Store Group ID must be positive.")]
        [Required(ErrorMessage = "Store Group ID is required.")]
        public int StoreGroupId { get; set; }

        [Required(ErrorMessage = "Is Active is required.")]
        public bool IsActive { get; set; }
    }
}
