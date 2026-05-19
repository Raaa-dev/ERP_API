using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ImplodeExplode.Dto
{
    public class ImplodeExplodeReadDto
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }

        public int StoreId { get; set; }

        /// <summary>
        /// Auto populate
        /// </summary>
        public string DocumentNumber { get; set; } = null!;

        public int BomItemStoreId { get; set; }

        public decimal BomQty { get; set; }

        public int ReasonCodeId { get; set; }

        public string? Remark { get; set; }

        public string? Status { get; set; }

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

        public string? BatchNo { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        public UserReadDto? CreatedByUser { get; set; }

        public UserReadDto? UpdatedByUser { get; set; }


        public ItemStoreMapReadDto BomItemStore { get; set; } = null!;

        public ItemMasterReadDto BomItem { get; set; } = null!;

        public CompanyReadDto Company { get; set; } = null!;


        public ReasonCodeMasterReadDto ReasonCode { get; set; } = null!;

        public StoreReadDto Store { get; set; } = null!;

        public List<ImplodeExplodeDetailReadDto>? ImplodeExplodeDetails { get; set; }

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }


    }
}
