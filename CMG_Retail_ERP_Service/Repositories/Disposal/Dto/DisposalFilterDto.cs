using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Disposal.Dto
{
    public class DisposalFilterDto
    {
        public string? DisposalNumber { get; set; }

        public int? SupplierId { get; set; }

        public int? SupplierContractId { get; set; }

        public int? StoreId { get; set; }


        /// <summary>
        /// DRAFTED, SUBMITTED, REJECTED, COLLECTED
        /// 
        /// •	Drafted: User created return.
        /// •	Submitted: User submitted return for approve.
        /// •	Rejected: User rejected submit transaction.
        /// </summary>
        public string? Status { get; set; } = null!;

        public int? DivisionId { get; set; }

        public int? CompanyId { get; set; }

        public int? ReasonCodeId { get; set; }

        public int? CreatedById { get; set; }

        public DateOnly? CreatedDateStart { get; set; }

        public DateOnly? CreatedDateEnd { get; set; }

        public bool? IsAwaitingApproval { get; set; }
    }

}
