using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseOrder.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto
{
    public class GoodReceivingReadDto
    {
        public int Id { get; set; }

        public string GrNumber { get; set; } = null!;

        public int CompanyId { get; set; }

        public int ReceivingStoreId { get; set; }

        public DateTime GrDate { get; set; }

        /// <summary>
        /// DRAFTED, PENDING_LCF, COMPLETED_RECEIVED, COMPLETED_MATCHING
        /// 
        /// - Drafted: Receiver create receiving and save. 
        /// - Pending LCF: applicable only on indent receiving. This status happened after indent receiving updated. 
        /// - Completed Received: Store supervisor update receiving. 
        /// - Completed Matching: Invoice Matching is Updated.
        /// </summary>
        public string Status { get; set; } = null!;

        public int? PoId { get; set; }

        public string DoNumber { get; set; } = null!;

        /// <summary>
        /// Auto-populated from Purchase Order
        /// </summary>
        public int SupplierId { get; set; }

        /// <summary>
        /// Auto-populated from Purchase Order
        /// </summary>
        public int SupplierContractId { get; set; }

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

        public CompanyReadDto Company { get; set; } = null!;

        public UserReadDto? CreatedByUser { get; set; }

        public UserReadDto? ReceivedByUser { get; set; }

        public UserReadDto? CompletedMatchingByUser { get; set; }

        public PurchaseOrderReadDto? Po { get; set; }

        public StoreReadDto ReceivingStore { get; set; } = null!;

        public CostChangeSupplierReadDto Supplier { get; set; } = null!;

        public CostChangeSupplierContractReadDto SupplierContract { get; set; } = null!;

        public UserReadDto? UpdatedByUser { get; set; }
        public List<GoodReceivingDetailReadDto>? GoodReceivingDetails { get; set; } = new List<GoodReceivingDetailReadDto>();

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }

    }
}
