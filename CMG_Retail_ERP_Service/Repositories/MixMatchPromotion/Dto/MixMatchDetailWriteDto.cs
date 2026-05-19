using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.MixMatchPromotion.Dto
{
    public class MixMatchDetailWriteDto
    {

       
        public int? ItemId { get; set; }


        public int? ItemGroupId { get; set; }

        /// <summary>
        /// NO_EFFECT, FIXED_PRICE
        /// </summary>
        [RegularExpression(
            "^(NO_EFFECT|FIXED_PRICE)$",
            ErrorMessage = "Effect Type must be one of: NO_EFFECT, FIXED_PRICE."
         )]
        [Required(ErrorMessage = "Effect Type is required.")]
        public string EffectType { get; set; } = null!;

        public decimal FixedPrice { get; set; }

        /// <summary>
        /// NO_TOTAL_EFFECT, TOTAL_QUANTITY, TOTAL_AMOUNT
        /// </summary>
        [RegularExpression(
          "^(NO_TOTAL_EFFECT|TOTAL_QUANTITY|TOTAL_AMOUNT)$",
              ErrorMessage = "Transaction Condition must be one of: NO_TOTAL_EFFECT, TOTAL_QUANTITY, TOTAL_AMOUNT."
           )]
        [Required(ErrorMessage = "Transaction Condition is required.")]
        public string TransactionCondition { get; set; } = null!;

        public decimal TotalQty { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
