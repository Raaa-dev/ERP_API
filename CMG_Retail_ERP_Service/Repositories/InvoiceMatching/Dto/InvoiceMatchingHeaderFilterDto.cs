using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.InvoiceMatching.Dto
{
    public class InvoiceMatchingHeaderFilterDto
    {
        public string? MatchNumber { get; set; } = null!;

        public int? SupplierId { get; set; }

        public int? CompanyId { get; set; }

        public int? StoreId { get; set; }

        /// <summary>
        /// Auto populate from Supplier Master
        /// </summary>
        public int? CurrencyId { get; set; }

        public int? SupplierContractId { get; set; }

 

        /// <summary>
        /// LOCAL, INDENT
        /// </summary>
        public string? SupplierType { get; set; } = null!;

        public int? CreditTermId { get; set; }

        public string? InvoiceNumber { get; set; } = null!;

        public string? PoNo { get; set; }

        public string? ReceivingNo { get; set; }

        public int? CreatedById { get; set; }

        public int? UpdatedById { get; set; }

        /// <summary>
        /// DRAFTED, PENDING, COMPLETED_MATCHING
        /// </summary>
        public string? Status { get; set; } = null!;


        /// <summary>
        /// AUTO, MANUAL
        /// </summary>
        public string? CreateMethod { get; set; }

        public DateOnly? CreatedDateStart { get; set; }

        public DateOnly? CreatedDateEnd { get; set; }

        //public DateOnly? InvoiceDateStart { get; set; }

        //public DateOnly? InvoiceDateEnd { get; set; }

        public DateOnly? MatchedDateStart { get; set; }

        public DateOnly? MatchedDateEnd { get; set; }

        public bool? IsAwaitingApproval { get; set; }




    }
}
