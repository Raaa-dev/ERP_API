using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;

namespace CMG_Retail_ERP_Service.Repositories.CostChange.Dto
{
    [DateRangeValidation(
       nameof(StartDate),
       nameof(EndDate),
       MaxYearsAhead = 10,
       AllowPast = false
   )]

    public class CostChangeWriteDto
    {

        [Required(ErrorMessage = "Cost Change Name is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Cost Change Name cannot start or end with a space.")]
        [MaxLength(200, ErrorMessage = "Cost Change Name cannot exceed 200 characters.")]
        public string CostChangeName { get; set; } = null!;

        [Required(ErrorMessage = "Start Date is required.")]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }



        /// <summary>
        /// PERMANENT, TEMPORARY
        /// •	Permanent: Effective date start from start date
        /// •	Temporary: Effective date start from start date and end on end date
        /// </summary>
        [RegularExpression(
           "^(PERMANENT|TEMPORARY)$",
           ErrorMessage = "Transaction Type must be one of: PERMANENT, TEMPORARY."
        )]
        [Required(ErrorMessage = "Transaction Type is required.")]
        public string TransactionType { get; set; } = null!;



        [Range(1, int.MaxValue, ErrorMessage = "Supplier Contract ID must be positive.")]
        [Required(ErrorMessage = "Supplier Contract ID is required.")]
        public int SupplierContractId { get; set; }

        /// <summary>
        /// System auto-generate priority of the price change, the priority will allow user to change later. System will prioritize the lower priority number to be effective over the larger priority number cost change
        /// </summary>
        
        [Required(ErrorMessage = "Priority is required.")]
        public short Priority { get; set; } = 10;

        [Required(ErrorMessage = "Store Code is required.")]
        public List<CostChangeStoreMapWriteDto>? CostChangeStoreMaps { get; set; }

        [Required(ErrorMessage = "Cost Change Details is required.")]
        public List<CostChangeDetailWriteDto>? CostChangeDetails { get; set; }

        public string? Remarks { get; set; }



    }
}
