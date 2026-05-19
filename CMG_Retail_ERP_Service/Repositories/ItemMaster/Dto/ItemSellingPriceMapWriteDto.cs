using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class ItemSellingPriceMapWriteDto
    {

        /// <summary>
        /// To select the retail tax rate of the item.
        /// The available options are displayed based on Tax Master (Output Type)
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Tax Rate ID must be positive.")]
        [Required(ErrorMessage = "Tax Rate ID is required.")]
        public int TaxRateId { get; set; }

        /// <summary>
        /// To input selling price, include tax, outlet price, wholesale, and delivery mart.
        /// </summary>
        [Range(1, 1000000, ErrorMessage = "Price Inc Tax must be greater than zero.")]
        [Required(ErrorMessage = "Price Inc Tax is required.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Price Inc Tax must have at most 2 decimal places.")]
        public decimal PriceIncTax { get; set; }


        [Range(1, 1000000, ErrorMessage = "Sell Price must be greater than zero.")]
        [Required(ErrorMessage = "Sell Price is required.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Sell Price must have at most 2 decimal places.")]
        public decimal SellPrice { get; set; }

        /// <summary>
        /// OUTLET_PRICE, WHOLESALE_PRICE, DELIVERY_MART_PRICE
        /// </summary>
        [RegularExpression(
           "^(OUTLET_PRICE|WHOLESALE_PRICE|DELIVERY_MART_PRICE)$",
           ErrorMessage = "Selling Price Type must be one of: OUTLET_PRICE, WHOLESALE_PRICE, DELIVERY_MART_PRICE."
        )]
        [Required(ErrorMessage = "Selling Price Type is required.")]
        public string SellingPriceType { get; set; } = null!;

 
    }
}
