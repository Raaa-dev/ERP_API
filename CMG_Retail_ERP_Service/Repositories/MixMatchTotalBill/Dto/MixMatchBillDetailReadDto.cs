using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill.Dto
{
    public class MixMatchBillDetailReadDto
    {
        public int Id { get; set; }

        public int MixMatchBillId { get; set; }

        public int ItemId { get; set; }

        /// <summary>
        /// Input offer unit price value or free quantity.
        /// </summary>
        public decimal OfferValue { get; set; }

        /// <summary>
        /// Maximum offer triggers for item (limit for the transaction).
        /// </summary>
        public decimal MaxOfferQty { get; set; }

        public ItemMasterReadDto Item { get; set; } = null!;

    }
}
