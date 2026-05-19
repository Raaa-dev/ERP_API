using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.PurchaseOrder.Dto
{
    public class PurchaseOrderDetailUpdateDto
    {

        public int Id { get; set; }

        public decimal OrderQty { get; set; }


        /// <summary>
        /// Allow user to input FOC quantity per
        /// </summary>
        public decimal? FocQty { get; set; }



 

    }
}
