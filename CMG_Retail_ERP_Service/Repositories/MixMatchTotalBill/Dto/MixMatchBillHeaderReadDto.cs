using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.MixMatchPromotion.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill.Dto
{
    public class MixMatchBillHeaderReadDto
    {
        public int Id { get; set; }

        public string TotalBillName { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        /// <summary>
        /// DRAFTED,EFFECTED
        /// </summary>
        public string Status { get; set; } = null!;

        //public bool? Mon { get; set; }

        //public bool? Tue { get; set; }

        //public bool? Wed { get; set; }

        //public bool? Thu { get; set; }

        //public bool? Fri { get; set; }

        //public bool? Sat { get; set; }

        //public bool? Sun { get; set; }

        public int CompanyId { get; set; }

        public string TotalBillOfferId { get; set; } = null!;

        public short Priority { get; set; }

        public decimal Threshold { get; set; }

        public int? CreatedByUserId { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? UpdatedByUserId { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public CostChangeCompanyReadDto Company { get; set; } = null!;

        public UserReadDto? CreatedByUser { get; set; }

        public UserReadDto? UpdatedByUser { get; set; }


        public List<MixMatchBillDetailReadDto>? MixMatchBillDetails { get; set; }

        public List<MixMatchBillStoreMapReadDto>? MixMatchBillStoreMaps { get; set; }

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }


    }
}
