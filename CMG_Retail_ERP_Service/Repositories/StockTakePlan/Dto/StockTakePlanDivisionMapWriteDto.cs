using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.StockTakePlan.Dto
{
    public class StockTakePlanDivisionMapWriteDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Division ID must be positive.")]
        [Required(ErrorMessage = "Division ID is required.")]
        public int DivisionId { get; set; }

        //public int StockTakePlanId { get; set; }
    }
}
