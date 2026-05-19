using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Tax.Dto
{
    public class TaxReadDto
    {
        public int Id { get; set; }

        public string TaxCode { get; set; } = null!;

        public string TaxDescription { get; set; } = null!;

        public string TaxType { get; set; } = null!;

        public decimal TaxRatePercentage { get; set; }

        public bool IsActive { get; set; }
    }
}
