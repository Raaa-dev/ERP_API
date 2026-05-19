using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto
{
    public class WorkflowStatusHistoryReadDto
    {
        public long Id { get; set; }

        /// <summary>
        /// PURCHASE_REQUEST
        /// </summary>
        public string EntityType { get; set; } = null!;

        public int EntityId { get; set; }

        /// <summary>
        /// SUBMITTED
        /// </summary>
        public string Status { get; set; } = null!;

        /// <summary>
        /// SUBMIT / APPROVE / REJECT / CANCEL
        /// </summary>
        public string Action { get; set; } = null!;

        public string? Remark { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public int? CreatedByUserId { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        public UserReadDto? CreatedByUser { get; set; }
    }
}
