using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.PurchaseOrder.Dto
{
    public class PurchaseOrderFilterDto
    {
        /// <summary>
        /// POD+STORECODE+YY+000001
        /// </summary>
        public string? PurchaseOrderNo { get; set; } = null!;

        /// <summary>
        /// Auto Generate from PR
        /// </summary>
        public string? PurchaseRequestNo { get; set; } = null!;

        public int? CompanyId { get; set; }

        public int? StoreId { get; set; }

        public int? SupplierId { get; set; }

        public int? SupplierContractId { get; set; }

        /// <summary>
        /// Auto populated from Supplier contract
        /// PO Expiry Date = PO Released Date + Leading time
        /// PO Expiry Date = 15.12.2025 + 6 = 21.12.2025
        /// </summary>
        public DateOnly? PoExpiryDate { get; set; }

        /// <summary>
        /// HELD, REQUEST_FOR_APPROVAL, RELEASED, FIRST_LEVEL_RECEIVED, PARTIAL_DELIVERED, REJECTED, CLOSED
        /// •	Held: PO status after PR was submitted
        /// •	Request for approval: PO requested for approval
        /// •	Released: PO has been released
        /// •	First Level Received: PO received first time
        /// •	Partial Delivered: Received partial item in PO
        /// •	Full delivered: Received all item in PO
        /// •	Rejected: PO was rejected by approver
        /// •	Closed: PO got over expiry date
        /// </summary>
        public string? Status { get; set; } = null!;


        public int? DeliveryLocationId { get; set; }

        public bool? IsPartialDelivered { get; set; }

        public int? CreatedById { get; set; }

        public bool? IsAwaitingApproval { get; set; }

        public bool? IsRemainingStock { get; set; }


        public DateOnly? ReleasedDateStart { get; set; }

        public DateOnly? ReleasedDateEnd { get; set; }

    }
}
