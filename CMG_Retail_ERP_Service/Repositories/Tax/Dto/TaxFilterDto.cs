using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Tax.Dto
{
    public class TaxFilterDto
    {
        public bool? IsActive { get; set; }

        [RegularExpression(
            "^(INPUT_TAX|OUTPUT_TAX)$",
        ErrorMessage = "Tax Type must be either 'INPUT_TAX' or 'OUTPUT_TAX'."
        )]
        public string? TaxType { get; set; }


    }
}
