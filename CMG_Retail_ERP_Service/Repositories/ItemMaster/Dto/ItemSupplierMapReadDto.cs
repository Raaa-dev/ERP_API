using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class ItemSupplierMapReadDto
    {
        public int Id { get; set; }

        public int SupplierContractId { get; set; }

        public int ItemId { get; set; }

        public int SupplierId { get; set; }

        /// <summary>
        /// To input the item unit cost excluding tax that is agreed by the supplier.
        /// </summary>
        public decimal UnitCostExclTax { get; set; }

       
        /// <summary>
        /// Auto populate from supplier
        /// </summary>
        public int? PurchaseTaxId { get; set; }

        /// <summary>
        /// Formula:
        /// Unit Cost Incl. Tax = (Unit Cost Excl. Tax + (Unit Cost Excl. Tax * Purchase Tax Rate))
        /// </summary>
        public decimal UnitCostInclTax { get; set; }

        /// <summary>
        /// Auto populate from supplier
        /// </summary>
        public decimal PurchaseTaxRatePercentage { get; set; }

        /// <summary>
        /// Auto generate from unit_cost_incl_tax
        /// </summary>
        public decimal UnitCostExclTax2dp { get; set; }

        /// <summary>
        /// Auto generate from unit_cost_excl_tax
        /// </summary>
        public decimal UnitCostInclTax2dp { get; set; }

        public bool IsPrimary { get; set; }

        public bool IsActive { get; set; }

        public int StoreId { get; set; }

        public StoreReadDto Store { get; set; }

        public SupplierReadDto Supplier { get; set; }
        public CostChangeSupplierContractReadDto SupplierContract { get; set; }
    }
}
