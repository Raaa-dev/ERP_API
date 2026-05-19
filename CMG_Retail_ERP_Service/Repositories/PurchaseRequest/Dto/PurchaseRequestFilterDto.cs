using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto
{
    public class PurchaseRequestFilterDto
    {
        public string? PrNo { get; set; }

        public int? CompanyId { get; set; }

        public int? StoreId { get; set; }

        public DateOnly? DeliveryDateStart { get; set; }

        public DateOnly? DeliveryDateEnd { get; set; }

        public DateOnly? CreatedDateStart { get; set; }

        public DateOnly? CreatedDateEnd { get; set; }

        /// <summary>
        /// PENDING, SUBMITTED, APPROVED
        /// </summary>
        public string? Status { get; set; } = null!;

        public int? DeliveryLocationId { get; set; }

        public bool? IsAwaitingApproval { get; set; }

        public int? CreatedByUserId { get; set; }

    }
}
