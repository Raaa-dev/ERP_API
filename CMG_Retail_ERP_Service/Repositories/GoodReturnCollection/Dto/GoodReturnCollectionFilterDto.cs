using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.GoodReturnCollection.Dto
{
    public class GoodReturnCollectionFilterDto
    {
        /// <summary>
        /// A GRN can only be collected once.
        /// </summary>
        public int? GoodReturnId { get; set; }

        public string? ReturnNumber { get; set; }

        public int? SupplierId { get; set; }

        public int? SupplierContractId { get; set; }

        public int? StoreId { get; set; }

        /// <summary>
        /// DRAFTED, SUBMITTED, REJECTED, COLLECTED
        /// 
        /// •	Drafted: User created return.
        /// •	Submitted: User submitted return for approve.
        /// •	Rejected: User rejected submit transaction.
        /// •	Collected: User update collected return.
        /// </summary>
        public string? Status { get; set; } = null!;

        public int? DivisionId { get; set; }

        public int? CompanyId { get; set; }

        public int? ReasonCodeId { get; set; }

        public int? CreatedById { get; set; }

        public int? CollectedByUserId { get; set; }


        public DateOnly? CollectedDateStart { get; set; }

        public DateOnly? CollectedDateEnd { get; set; }

        public DateOnly? CreatedDateStart { get; set; }

        public DateOnly? CreatedDateEnd { get; set; }

    }
}
