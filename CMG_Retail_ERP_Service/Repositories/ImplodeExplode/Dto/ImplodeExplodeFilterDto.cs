using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ImplodeExplode.Dto
{
    public class ImplodeExplodeFilterDto
    {
        public int? CompanyId { get; set; }

        public int? StoreId { get; set; }

        public int? ReasonCodeId { get; set; }

        public string? DocumentNumber { get; set; } = null!;

        public string? Status { get; set; }

        public string? PrepackItem { get; set; }

        public int? CreatedByUserId { get; set; }



    }
}
