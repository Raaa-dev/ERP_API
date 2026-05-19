using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.CostChange.Dto
{
    public class CostChangeDetailReadDto
    {
        public int Id { get; set; }

        public int CostChangeId { get; set; }

        public int ItemId { get; set; }

        /// <summary>
        /// Allow user to input new item unit cost
        /// </summary>
        public decimal NewCost { get; set; }

        /// <summary>
        /// System displaying current effective item unit cost
        /// </summary>
        public decimal CurrentCost { get; set; }

        public ItemMasterReadDto? Item { get; set; }
    }
}
