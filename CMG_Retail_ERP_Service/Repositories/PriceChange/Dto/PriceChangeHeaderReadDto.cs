using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.PriceChange.Dto
{
    public class PriceChangeHeaderReadDto
    {
        public int Id { get; set; }

        public string PriceChangeName { get; set; } = null!;

        public int CompanyId { get; set; }

        /// <summary>
        /// &apos;PERMANENT&apos; or &apos;TEMPORARY&apos;.
        /// 
        /// •	Permanent: Effective date start from start date
        /// •	Temporary: Effective date start from start date and end on end date
        /// </summary>
        public string TransactionType { get; set; } = null!;

        /// <summary>
        /// &apos;PERCENTAGE&apos;, &apos;AMOUNT&apos;
        /// 
        /// •	Percentage (Available only for Temporary transaction type)
        /// •	Amount
        /// </summary>
        public string DiscountType { get; set; } = null!;

        /// <summary>
        /// Effective start date and time.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Effective end date and time (for &apos;Temporary&apos; types).
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// &apos;DRAFTED&apos;, &apos;EFFECTED&apos;
        /// </summary>
        public string? Status { get; set; }

        public string? Remarks { get; set; }

        public short? Priority { get; set; }

        public string PriceChangeId { get; set; } = null!;

        /// <summary>
        /// Allow user to choose to allow/disallow additional the price change with membership tier discount
        /// </summary>
        public bool IsBlockMembershipTierDiscount { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public int? CreatedByUserId { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public int? UpdatedByUserId { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        public CostChangeCompanyReadDto Company { get; set; } = null!;

        public UserReadDto? CreatedByUser { get; set; }

        public UserReadDto? UpdatedByUser { get; set; }

        public List<PriceChangeDetailReadDto>? PriceChangeDetails { get; set; }

        public List<PriceChangeStoreMapReadDto>? PriceChangeStoreMaps { get; set; }

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }

    }
}
