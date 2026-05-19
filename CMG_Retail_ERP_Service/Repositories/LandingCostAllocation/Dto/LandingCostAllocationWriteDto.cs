using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto;

namespace CMG_Retail_ERP_Service.Repositories.LandingCostAllocation.Dto
{
    public class LandingCostAllocationWriteDto
    {

        [Range(1, int.MaxValue, ErrorMessage = "Store ID must be positive.")]
        [Required(ErrorMessage = "Store ID is required.")]
        public int StoreId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Good Receiving ID must be positive.")]
        [Required(ErrorMessage = "Good Receiving ID is required.")]
        public int GrId { get; set; }

        [Required(ErrorMessage = "Landing Cost Allocation Details is required.")]
        public List<LandingCostAllocationDetailWriteDto>? LandingCostAllocationDetails { get; set; }
    }
}
