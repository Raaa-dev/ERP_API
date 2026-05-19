using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.AuditLog.Dto
{
    public class AuditLogFilterDto
    {
        public string? ActionType { get; set; }

        public int? UserId { get; set; }
    }
}
