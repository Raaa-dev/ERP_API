using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto;
using CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto;
using CMG_Retail_ERP_Service.Repositories.GoodReturnCollection.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.CreditNoteMatching.Dto
{
    public class CreditNoteMatchingReadDto
    {
        public int Id { get; set; }

        /// <summary>
        /// Date Finance performed CN matching.
        /// </summary>
        public DateOnly DocumentDate { get; set; }

        /// <summary>
        /// &apos;DRAFTED&apos;, &apos;UPDATED&apos;.
        /// </summary>
        public string Status { get; set; } = null!;

        public int CompanyId { get; set; }

        public int StoreId { get; set; }

        public int GoodReturnId { get; set; }

        public int GoodReturnCollectionId { get; set; }

        public string DocumentNumber { get; set; } = null!;

        public DateOnly? DocumentReceivedDate { get; set; }

        /// <summary>
        /// Input total amount exclude tax based on supplier document.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Input tax amount based on supplier document.
        /// </summary>
        public decimal TaxAmount { get; set; }

        /// <summary>
        /// Auto generated amount_incl_tax = amount + tax_amount
        /// </summary>
        public decimal? AmountInclTax { get; set; }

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

        public UserReadDto? CreatedByUser { get; set; }

        public UserReadDto? ApprovedByUser { get; set; }


        public GoodReturnCompanyReadDto Company { get; set; } = null!;

        public GoodReturnStoreReadDto Store { get; set; } = null!;


        public GoodReturnReadDto GoodReturn { get; set; }

        public GoodReturnCollectionReadDto GoodReturnCollection { get; set; }

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }

    }
}
