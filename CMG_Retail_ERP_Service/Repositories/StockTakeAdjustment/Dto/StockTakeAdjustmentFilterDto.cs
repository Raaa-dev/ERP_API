using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.StockTakeAdjustment.Dto
{
    public class StockTakeAdjustmentFilterDto
    {
        public string? PlanId { get; set; } = null!;

        public int? CompanyId { get; set; }

        public int? StoreId { get; set; }

        public string? PlanName { get; set; } = null!;

        /// <summary>
        /// MONTHLY, BI_ANNUAL, ANNUAL
        /// 
        /// •	Monthly: To count by month.
        /// •	Bi-Annual: To count by half a year.
        /// •	Annual: To count one time per year.
        /// </summary>
        public string? StockTakeType { get; set; } = null!;

        /// <summary>
        /// DRAFTED, EXECUTED
        /// </summary>
        public string? Status { get; set; } = null!;

        public DateOnly? FreezingDateStart { get; set; }

        public DateOnly? FreezingDateEnd { get; set; }

        public DateOnly? CreatedDateStart { get; set; }

        public DateOnly? CreatedDateEnd { get; set; }

        public int? ExecutedByUserId { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public int? CreatedByUserId { get; set; }
    }
}
