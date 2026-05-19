using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.LandingCostAllocation.Dto
{
    public class LandingCostAllocationFilterDto
    {

        public int? GrId { get; set; }

        /// <summary>
        /// PENDING, PROCESSING, UPDATED, CANCELLED
        /// </summary>
        public string? Status { get; set; } = null!;

        public string? DocumentNo { get; set; } = null!;

        public string? ReceivingNo { get; set; } = null!;

        public int? CompanyId { get; set; }

        public int? StoreId { get; set; }

        public int? SupplierId { get; set; }

        public int? SupplierContractId { get; set; }

        public DateOnly? ApprovedDateStart { get; set; }

        public DateOnly? ApprovedDateEnd { get; set; }

        public DateOnly? CreatedDateStart { get; set; }

        public DateOnly? CreatedDateEnd { get; set; }

        public bool? IsAwaitingApproval { get; set; }

        public int? CreatedByUserId { get; set; }


    }
}
