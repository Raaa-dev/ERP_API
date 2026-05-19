using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.PriceChange.Dto
{
    public class PriceChangeHeaderFilterDto
    {
        public int? CompanyId { get; set; }

        public int? StoreId { get; set; }

        public string? PriceChangeId { get; set; } = null!;

        public string? PriceChangeName { get; set; } = null!;


        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        /// <summary>
        /// DRAFTED,EFFECTED
        /// </summary>
        public string? Status { get; set; } = null!;


        public string? TransactionType { get; set; } = null!;
        /// <summary>
        /// &apos;PERCENTAGE&apos;, &apos;AMOUNT&apos;
        /// 
        /// •	Percentage (Available only for Temporary transaction type)
        /// •	Amount
        /// </summary>
        public string? DiscountType { get; set; } = null!;


        public int? CreatedByUserId { get; set; }


        public DateOnly? CreatedDateStart { get; set; }

        public DateOnly? CreatedDateEnd { get; set; }

        public DateOnly? CreatedDate { get; set; }

        public string? StoreCode { get; set; }

        public bool? IsNotSyncPos { get; set; }

    }
}
