using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.InventoryAdjustment.Dto
{
    public class InventoryAdjustmentReadDto
    {
        public int Id { get; set; }

        public string? AdjustmentNumber { get; set; }

        public int StoreId { get; set; }

        /// <summary>
        /// OUT, IN
        /// 
        /// •	Out: To decrease inventory/cost
        /// •	In: To increase inventory/cost
        /// </summary>
        public string AdjustmentType { get; set; } = null!;

        public int? ReasonCodeId { get; set; }

        /// <summary>
        /// DRAFTED, SUBMITTED, REJECTED, APPROVED
        /// </summary>
        public string Status { get; set; } = null!;

        public DateTime? ApprovedDate { get; set; }

        public string? Remark { get; set; }

        public DateTime? SubmittedDate { get; set; }

        public DateTime? RejectedDate { get; set; }

        public int CompanyId { get; set; }

        public int DivisionId { get; set; }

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

        public int? ApprovedByUserId { get; set; }

        public int? SubmittedByUserId { get; set; }

        public int? RejectedByUserId { get; set; }


        public CompanyReadDto? Company { get; set; }

        public StoreReadDto? Store { get; set; }

        public ItemDivisionReadDto? ItemDivision { get; set; }

        public ReasonCodeMasterReadDto? ReasonCode { get; set; }

        public UserReadDto? CreatedByUser { get; set; }

        public UserReadDto? RejectedByUser { get; set; }

        public UserReadDto? ApprovedByUser { get; set; }

        public UserReadDto? SubmittedByUser { get; set; }

        public UserReadDto? UpdatedByUser { get; set; }

        public bool? IsCanApprove { get; set; }

        public List<InventoryAdjustmentDetailReadDto>? InventoryAdjustmentDetails { get; set; }

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }

    }
}
