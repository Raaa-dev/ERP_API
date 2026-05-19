using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class ItemStatusUpdateDto
    {
        [Required(ErrorMessage = "Item ID is required.")]
        public List<int> ItemId { get; set; }


        /// <summary>
        /// IN_PROGRESS, ACTIVE, DEACTIVATE, HOLD_ORDER, STOP_SELLING, DISCONTINUE
        /// </summary>
        [RegularExpression(
           "^(ACTIVE|DEACTIVATE|HOLD_ORDER|STOP_SELLING|DISCONTINUE)$",
           ErrorMessage = "Status must be one of: ACTIVE, DEACTIVATE, HOLD_ORDER, STOP_SELLING, DISCONTINUE."
        )]
        [Required(ErrorMessage = "Status is required.")]
        public string? Status { get; set; }

        public DateOnly? HoldOrderFromDate { get; set; }

        public DateOnly? HoldOrderToDate { get; set; }

    }
}
