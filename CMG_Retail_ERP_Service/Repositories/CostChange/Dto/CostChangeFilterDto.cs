using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.CostChange.Dto
{
    public class CostChangeFilterDto
    {
        public int? CompanyId { get; set; }

        public int? StoreId { get; set; }

        public string? CostChangeCode { get; set; } = null!;

        public string? CostChangeName { get; set; } = null!;


        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        /// <summary>
        /// DRAFTED,EFFECTED
        /// </summary>
        public string? Status { get; set; } = null!;

        public int? CreatedByUserId { get; set; }

        /// <summary>
        /// PERMANENT, TEMPORARY
        /// •	Permanent: Effective date start from start date
        /// •	Temporary: Effective date start from start date and end on end date
        /// </summary>
        public string? TransactionType { get; set; } = null!;

        public int? SupplierId { get; set; }

        public int? SupplierContractId { get; set; }

    }
}
