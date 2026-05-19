using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.UOM.Dto;

namespace CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto
{
    public class PurchaseRequestDetailReadDto
    {
        public int Id { get; set; }

        public int PrId { get; set; }

        public int ItemStoreId { get; set; }

        public int OrderUomId { get; set; }

        public decimal OrderQty { get; set; }

        /// <summary>
        /// Formulation: Order UOM * Order quantity
        /// </summary>
        public decimal TotalOrder { get; set; }

        public decimal UomQtyPerCase { get; set; }

        public decimal UnitCostExclTax { get; set; }

        public decimal PurchaseTaxRatePercentage { get; set; }

        public ItemStoreMapReadDto? ItemStore { get; set; }

        public ItemMasterReadDto? Item { get; set; }

        public UOMReadDto? OrderUom { get; set; }


    }
}
