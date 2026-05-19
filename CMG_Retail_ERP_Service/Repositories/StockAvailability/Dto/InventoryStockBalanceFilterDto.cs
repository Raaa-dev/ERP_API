using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.StockAvailability.Dto
{
    public class InventoryStockBalanceFilterDto
    {
        [Required(ErrorMessage = "Company is required.")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Store is required.")]
        public int StoreId { get; set; }

        public string? SkuCode { get; set; }

    }
}
