using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.LandingCostAllocation.Dto
{
    public class LandingCostAllocationDetailUpdateDto
    {
        public int Id { get; set; } = 0;

        [Range(1, int.MaxValue, ErrorMessage = "Supplier Contract ID must be positive.")]
        [Required(ErrorMessage = "Supplier Contract ID is required.")]
        public int SupplierContractId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Landing Cost Factor ID must be positive.")]
        [Required(ErrorMessage = "Landing Cost Factor ID is required.")]
        public int LandingCostFactorId { get; set; }

        [Range(1, 1000000, ErrorMessage = "Amount must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "Amount is required.")]
        public decimal Amount { get; set; }
    }
}
