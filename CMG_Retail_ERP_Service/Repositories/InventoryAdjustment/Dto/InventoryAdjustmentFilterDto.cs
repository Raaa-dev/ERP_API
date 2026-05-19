using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.InventoryAdjustment.Dto
{
    public class InventoryAdjustmentFilterDto
    {
        public int? CompanyId { get; set; }

        public int? StoreId { get; set; }


        public string? AdjustmentNumber { get; set; }

        public string? Status { get; set; }


        public int? SupplierId { get; set; }

        public int? SupplierContractId { get; set; }


        public int? DivisionId { get; set; }


        public string? SkuCode { get; set; } = null!;


        public DateOnly? CreatedDateStart { get; set; }

        public DateOnly? CreatedDateEnd { get; set; }

        public DateOnly? ApprovedDateStart { get; set; }

        public DateOnly? ApprovedDateEnd { get; set; }

        public string? AdjustmentType { get; set; } = null!;


        public int? ReasonCodeId { get; set; }

        public bool? IsAwaitingApproval { get; set; }

        public int? CreatedByUserId { get; set; }

        public int? ApprovedByUserId { get; set; }


    }
}
