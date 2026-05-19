using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.StockTakePlan.Dto;
using CMG_Retail_ERP_Service.Repositories.StockTakeSubmission.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StockTakeAdjustment.Dto
{
    public class StockTakeAdjustmentReadDto
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }

        public int StoreId { get; set; }

        public int StockTakePlanId { get; set; }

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

        public StockTakePlanReadDto StockTakePlan { get; set; } = null!;

        public UserReadDto? CreatedByUser { get; set; }

        public virtual UserMaster? UpdatedByUser { get; set; }

        public List<StockTakeAdjustmentDetailReadDto>? StockTakeAdjustmentDetails { get; set; }



    }
}
