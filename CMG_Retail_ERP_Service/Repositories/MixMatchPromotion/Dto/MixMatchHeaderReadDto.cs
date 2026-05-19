using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.MixMatchPromotion.Dto
{
    public class MixMatchHeaderReadDto
    {
        public int Id { get; set; }

        /// <summary>
        /// PURCHASE_AT_QUANTITY, PURCHASE_AT_AMOUNT
        /// </summary>
        public string Type { get; set; } = null!;

        public string MixMatchName { get; set; } = null!;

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

        public string MixMatchId { get; set; } = null!;

        public short Priority { get; set; }

        public CostChangeCompanyReadDto Company { get; set; } = null!;

        public List<MixMatchDetailReadDto>? MixMatchDetails { get; set; }

        public List<MixMatchStoreMapReadDto>? MixMatchStoreMaps { get; set; }

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }


    }
}
