using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StockTakePlan.Dto
{
    public class StockTakePlanReadDto
    {
        public int Id { get; set; }

        public string PlanId { get; set; } = null!;

        public int StoreId { get; set; }

        public string PlanName { get; set; } = null!;

        public DateOnly FreezingDate { get; set; }

        public DateTime? ExecutionDate { get; set; }

        public int CompanyId { get; set; }

        /// <summary>
        /// DRAFTED, EXECUTED
        /// </summary>
        public string Status { get; set; } = null!;

        /// <summary>
        /// MONTHLY, BI_ANNUAL, ANNUAL
        /// 
        /// •	Monthly: To count by month.
        /// •	Bi-Annual: To count by half a year.
        /// •	Annual: To count one time per year.
        /// </summary>
        public string StockTakeType { get; set; } = null!;

        public int? ExecutedByUserId { get; set; }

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

        public StoreReadDto Store { get; set; } = null!;


        public UserReadDto? CreatedByUser { get; set; }

        public UserReadDto? UpdatedByUser { get; set; }


        public UserReadDto? ExecutedByUser { get; set; }


        public List<StockTakePlanDivisionMapReadDto>? StockTakePlanDivisionMaps { get; set; }

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }

    }
}
