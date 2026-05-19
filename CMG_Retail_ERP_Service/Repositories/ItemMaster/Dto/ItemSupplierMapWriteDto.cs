using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class ItemSupplierMapWriteDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Supplier Contract ID must be positive.")]
        [Required(ErrorMessage = "Supplier Contract ID is required.")]
        public int SupplierContractId { get; set; }


        [Range(1, int.MaxValue, ErrorMessage = "Supplier ID must be positive.")]
        [Required(ErrorMessage = "Supplier ID is required.")]
        public int SupplierId { get; set; }

        /// <summary>
        /// To input the item unit cost excluding tax that is agreed by the supplier.
        /// </summary>
        [Range(1, 1000000, ErrorMessage = "Unit Cost Excl Tax must be greater than zero.")]
        [Required(ErrorMessage = "Unit Cost Excl Tax is required.")]
        [RegularExpression(@"^\d+(\.\d{1,4})?$", ErrorMessage = "Unit Cost Excl Tax must have at most 4 decimal places.")]
        public decimal UnitCostExclTax { get; set; }

        [Required(ErrorMessage = "Is Primary is required.")]
        public bool IsPrimary { get; set; }


        public bool? IsActive { get; set; } = true;
    }
}
