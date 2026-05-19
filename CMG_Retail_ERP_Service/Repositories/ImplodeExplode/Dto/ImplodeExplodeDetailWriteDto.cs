using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;

namespace CMG_Retail_ERP_Service.Repositories.ImplodeExplode.Dto
{
    public class ImplodeExplodeDetailWriteDto
    {

        public decimal InnerQty { get; set; }

        public decimal UnitCost { get; set; }

        public decimal TotalCost { get; set; }

        public int InnerItemId { get; set; }

        public string? BatchNo { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        public long? InventoryBatchId { get; set; }


    }
}
