using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.AuditLog.Dto
{
    public class AuditLogWriteDto
    {
        public int? UserId { get; set; }
        public string Action { get; set; } = "";
        public string TableName { get; set; } = "";
        public string? RecordId { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public DateTime Timestamp { get; set; }
        public Guid? GroupId { get; set; }


    }
}
