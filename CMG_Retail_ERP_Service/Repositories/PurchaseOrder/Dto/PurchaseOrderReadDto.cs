using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;
using CMG_Retail_ERP_Service.Repositories.DeliveryLocationMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.PurchaseOrder.Dto
{
    public class PurchaseOrderReadDto
    {
        public int Id { get; set; }

        /// <summary>
        /// POD+STORECODE+YY+000001
        /// </summary>
        public string PurchaseOrderNo { get; set; } = null!;

        /// <summary>
        /// Auto Generate from PR
        /// </summary>
        public string PurchaseRequestNo { get; set; } = null!;

        public int CompanyId { get; set; }

        public int StoreId { get; set; }

        public int SupplierId { get; set; }

        public int SupplierContractId { get; set; }

        public int CurrencyId { get; set; }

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

        public DateTime? ReleasedDate { get; set; }


        public int? DeliveryLocationId { get; set; }

        /// <summary>
        /// Auto populate from supplier contract
        /// if contract condition type amount = PO Amount - Minimum Buying Limit (amount)
        /// if contract condition type quantity = PO Quantity - Minimum Buying Limit (quantity)
        /// </summary>
        public decimal OrderThreshold { get; set; }

        public int RefPrId { get; set; }

        public decimal SubTotal { get; set; }

        public int? PurchaseTaxRateId { get; set; }

        public decimal PurchaseTaxRatePercentage { get; set; }

        public decimal TotalTaxAmount { get; set; }

        public decimal GrandTotal { get; set; }

        public decimal TotalOrderedQty { get; set; }

        public decimal TotalReceivedQty { get; set; }

        public decimal TotalRemainingQty { get; set; }

        public decimal TotalFocQty { get; set; }

        public decimal TotalFocReceivedQty { get; set; }

        public bool? IsCanApprove { get; set; }

        public UserReadDto? SubmittedByUser { get; set; }

        public UserReadDto? ApprovedByUser { get; set; }

        public PurchaseRequestCompanyReadDto? Company { get; set; }

        public PurchaseRequestStoreReadDto? Store { get; set; }

        public CostChangeSupplierReadDto? Supplier { get; set; }

        public CostChangeSupplierContractReadDto? SupplierContract { get; set; }

        public TaxReadDto? PurchaseTaxRate { get; set; }

        public CurrencyReadDto? Currency { get; set; }

        public DeliveryLocationReadDto? DeliveryLocation { get; set; }

        public List<PurchaseOrderDetailReadDto>? PurchaseOrderDetails { get; set; }

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }

    }
}
