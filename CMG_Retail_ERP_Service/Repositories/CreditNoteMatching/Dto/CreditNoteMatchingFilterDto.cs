using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.CreditNoteMatching.Dto
{
    public class CreditNoteMatchingFilterDto
    {
        public string? Status { get; set; }

        public int? GoodReturnId { get; set; }

        public string? DocumentNumber { get; set; } = null!;

        /// <summary>
        /// Date Finance performed CN matching.
        /// </summary>
        public DateOnly? DocumentDate { get; set; }


        public DateOnly? DocumentReceivedDate { get; set; }

        public string? ReturnNumber { get; set; }

        public int? SupplierId { get; set; }

        public int? SupplierContractId { get; set; }

        public int? StoreId { get; set; }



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
