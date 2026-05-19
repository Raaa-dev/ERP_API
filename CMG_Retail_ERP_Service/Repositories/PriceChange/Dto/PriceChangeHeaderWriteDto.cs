using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;

namespace CMG_Retail_ERP_Service.Repositories.PriceChange.Dto
{
    public class PriceChangeHeaderWriteDto
    {
        [Required(ErrorMessage = "Price Change Name is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Price Change Name cannot start or end with a space.")]
        [MaxLength(200, ErrorMessage = "Price Change Name cannot exceed 200 characters.")]
        public string PriceChangeName { get; set; } = null!;

        /// <summary>
        /// &apos;PERMANENT&apos; or &apos;TEMPORARY&apos;.
        /// 
        /// •	Permanent: Effective date start from start date
        /// •	Temporary: Effective date start from start date and end on end date
        /// </summary>
        [RegularExpression(
           "^(PERMANENT|TEMPORARY)$",
           ErrorMessage = "Transaction Type must be one of: PERMANENT, TEMPORARY."
        )]
        [Required(ErrorMessage = "Transaction Type is required.")]
        public string TransactionType { get; set; } = null!;

        /// <summary>
        /// &apos;PERCENTAGE&apos;, &apos;AMOUNT&apos;
        /// 
        /// •	Percentage (Available only for Temporary transaction type)
        /// •	Amount
        /// </summary>
        [RegularExpression(
            "^(PERCENTAGE|AMOUNT)$",
            ErrorMessage = "Discount Type must be one of: PERCENTAGE, AMOUNT."
         )]
        [Required(ErrorMessage = "Discount Type is required.")]
        public string DiscountType { get; set; } = null!;

        /// <summary>
        /// Effective start date and time.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Effective end date and time (for &apos;Temporary&apos; types).
        /// </summary>
        public DateTime? EndDate { get; set; }

       
        public string? Remarks { get; set; }

        public short? Priority { get; set; }

        /// <summary>
        /// Allow user to choose to allow/disallow additional the price change with membership tier discount
        /// </summary>
        [Required(ErrorMessage = "Is Block Membership Tier Discount is required.")]
        public bool IsBlockMembershipTierDiscount { get; set; }

        [Required(ErrorMessage = "Store Code is required.")]
        public List<CostChangeStoreMapWriteDto>? PriceChangeStoreMaps { get; set; }

        [Required(ErrorMessage = "Price Change Details is required.")]
        public List<PriceChangeDetailWriteDto>? PriceChangeDetails { get; set; }

    }
}
