using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.StockTakeSubmission.Dto
{
    public class StockTakeSubmissionDetailWriteDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Item ID must be positive.")]
        [Required(ErrorMessage = "Item ID is required.")]
        public int ItemId { get; set; }


        [Range(0, 1000000, ErrorMessage = "Qty must be between 0 and 1,000,000.")]
        [Required(ErrorMessage = "Qty is required.")]
        public decimal Qty { get; set; }
    }
}
