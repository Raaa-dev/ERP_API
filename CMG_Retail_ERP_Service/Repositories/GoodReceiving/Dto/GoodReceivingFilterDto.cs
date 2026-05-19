using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto
{
    public class GoodReceivingFilterDto
    {
        public int? CompanyId { get; set; }
        public int? ReceivingStoreId { get; set; }
        public string? poNo { get; set; }

        public string? Status { get; set; } = null!;
        public string? DoNumber { get; set; } = null!;
        public int? SupplierId { get; set; }
        public int? SupplierContractId { get; set; }

        public int? CreatedById { get; set; }

        public int? ReceivedById { get; set; }

        public DateOnly? GoodReceivingDateStart { get; set; }

        public DateOnly? GoodReceivingDateEnd { get; set; }

        public DateOnly? CreatedDateStart { get; set; }

        public DateOnly? CreatedDateEnd { get; set; }
        public bool? IsAwaitingApproval { get; set; }

    }
}
