using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class InventoryBatchFilterDto
    {
        [Required(ErrorMessage = "Store ID is required.")]
        public int StoreId { get; set; }

        [Required(ErrorMessage = "Item ID is required.")]
        public int ItemId { get; set; }

      
    }
}
