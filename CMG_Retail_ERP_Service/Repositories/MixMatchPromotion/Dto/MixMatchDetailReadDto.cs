using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ItemGroup.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.MixMatchPromotion.Dto
{
    public class MixMatchDetailReadDto
    {
        public int Id { get; set; }

        public int MixMatchId { get; set; }

        public int? ItemId { get; set; }

        public int? ItemGroupId { get; set; }

        /// <summary>
        /// NO_EFFECT, FIXED_PRICE
        /// </summary>
        public string EffectType { get; set; } = null!;

        public decimal FixedPrice { get; set; }

        /// <summary>
        /// NO_TOTAL_EFFECT, TOTAL_QUANTITY, TOTAL_AMOUNT
        /// </summary>
        public string TransactionCondition { get; set; } = null!;

        public decimal TotalQty { get; set; }

        public decimal TotalAmount { get; set; }

        public ItemMasterReadDto? Item { get; set; }

        public ItemGroupReadDto? ItemGroup { get; set; }

    }
}
