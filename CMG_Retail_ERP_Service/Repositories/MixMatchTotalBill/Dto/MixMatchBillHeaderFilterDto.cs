using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill.Dto
{
    public class MixMatchBillHeaderFilterDto
    {
        public string? TotalBillOfferId { get; set; } = null!;

        public string? TotalBillName { get; set; } = null!;

        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        /// <summary>
        /// DRAFTED,EFFECTED
        /// </summary>
        public string? Status { get; set; } = null!;

        public int? CompanyId { get; set; }

        public int? CreatedByUserId { get; set; }

        public DateOnly? CreatedDateStart { get; set; }

        public DateOnly? CreatedDateEnd { get; set; }

        public DateOnly? CreatedDate { get; set; }

        public string? StoreCode { get; set; }

        public bool? IsNotSyncPos { get; set; }

    }
}
