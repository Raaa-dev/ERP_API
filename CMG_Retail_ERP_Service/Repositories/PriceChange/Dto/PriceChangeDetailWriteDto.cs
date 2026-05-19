using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.PriceChange.Dto
{
    public class PriceChangeDetailWriteDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Item ID must be positive.")]
        [Required(ErrorMessage = "Item ID is required.")]
        public int ItemId { get; set; }

        [Range(1, 1000000, ErrorMessage = "New Price must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "New Price is required.")]
        public decimal NewPrice { get; set; }

        [Range(1, 1000000, ErrorMessage = "New Wholesale Price must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "New Wholesale Price is required.")]
        public decimal NewWholesalePrice { get; set; }

        [Range(1, 1000000, ErrorMessage = "New Delivery Mart Price must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "New Delivery Mart Price is required.")]
        public decimal NewDeliveryMartPrice { get; set; }

    }
}
