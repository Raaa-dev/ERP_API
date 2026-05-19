using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.LandingCostAllocation.Dto
{
    public class LandingCostAllocationReadDto
    {
        public int Id { get; set; }

        public int StoreId { get; set; }

        public int GrId { get; set; }

        /// <summary>
        /// PENDING, PROCESSING, UPDATED, CANCELLED
        /// </summary>
        public string Status { get; set; } = null!;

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

        public string DocumentNo { get; set; } = null!;

        public decimal TotalAmount { get; set; }

        public GoodReceivingReadDto Gr { get; set; } = null!;

        public PurchaseRequestCompanyReadDto? Company { get; set; }

        public StoreReadDto Store { get; set; } = null!;

        public UserReadDto? CreatedByUser { get; set; }

        public UserReadDto? UpdatedByUser { get; set; }

        public UserReadDto? ApprovedByUser { get; set; }


        public List<LandingCostAllocationDetailReadDto>? LandingCostAllocationDetails { get; set; } = new List<LandingCostAllocationDetailReadDto>();

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }
    }
}
