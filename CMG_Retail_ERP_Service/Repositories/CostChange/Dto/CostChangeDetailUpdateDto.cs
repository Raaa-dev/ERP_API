using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.CostChange.Dto
{
    public class CostChangeDetailUpdateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Item Store ID must be positive.")]
        [Required(ErrorMessage = "Item Store ID is required.")]
        public int ItemStoreId { get; set; }

        /// <summary>
        /// Allow user to input new item unit cost
        /// </summary>
        [Range(1, 1000000, ErrorMessage = "New Cost must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "New Cost is required.")]
        public decimal NewCost { get; set; }
    }
}
