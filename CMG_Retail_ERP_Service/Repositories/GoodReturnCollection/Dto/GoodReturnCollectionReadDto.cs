using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.GoodReturnCollection.Dto
{
    public class GoodReturnCollectionReadDto
    {
        public int Id { get; set; }

        /// <summary>
        /// A GRN can only be collected once.
        /// </summary>
        public int GoodReturnId { get; set; }

        /// <summary>
        /// Date the supplier came to collect (e.g., &apos;2025-11-04&apos;).
        /// </summary>
        public DateTime? CollectionDate { get; set; }

        /// <summary>
        /// User who performed the &apos;Perform Collect&apos; function.
        /// </summary>
        public int? CollectedByUserId { get; set; }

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

        /// <summary>
        /// DRAFTED, UPDATED
        /// 
        /// •	Drafted: User created return.
        /// •	Submitted: User submitted return for approve.
        /// </summary>
        public string Status { get; set; } = null!;

        public string CollectMethod { get; set; } = null!;

        public decimal? TotalAmount { get; set; }

        public decimal? TotalTaxAmount { get; set; }

        public decimal? TotalAmtInclTax { get; set; }

        public GoodReturnCompanyReadDto Company { get; set; } = null!;

        public ItemDivisionReadDto Division { get; set; } = null!;

        public GoodReturnStoreReadDto Store { get; set; } = null!;

        public CostChangeSupplierReadDto Supplier { get; set; } = null!;

        public CostChangeSupplierContractReadDto SupplierContract { get; set; } = null!;

        public TaxReadDto Tax { get; set; }

        public GoodReturnReadDto GoodReturn { get; set; }

        public UserReadDto? CollectedByUser { get; set; }

        public UserReadDto? CreatedByUser { get; set; }
        public UserReadDto? UpdatedByUser { get; set; }

        public List<GoodReturnCollectionDetailReadDto>? GoodsReturnCollectionDetails { get; set; }

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }



    }
}
