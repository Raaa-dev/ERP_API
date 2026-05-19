using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Supplier.Dto
{
    public class SupplierFilterDto
    {
        public bool? IsActive { get; set; }

        public string? SupplierSource { get; set; }

        public string? SupplierType { get; set; }

        public string? PaymentMethod { get; set; }

        public int? CountryId { get; set; }

        public int? StateProvinceId { get; set; }

        public bool? IsLandingCostFactor { get; set; }

    }
}
