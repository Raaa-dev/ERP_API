using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.AuditLog.Dto
{
    public class AuditLogReadDto
    {
        public long Id { get; set; }

        public int? UserId { get; set; }

        public DateTime Timestamp { get; set; }

        public string Action { get; set; } = null!;

        public string TableName { get; set; } = null!;

        public string? RecordId { get; set; }

        public string? OldValues { get; set; }

        public string? NewValues { get; set; }

        public UserReadDto? User { get; set; }
    }

    public class AuditLogGroupedDto
    {
        // The key that groups all related changes (the transaction GUID)
        public string GroupId { get; set; } = null!;

        // Collection of all OldValues JSON dictionaries in this transaction
        public List<Dictionary<string, object>> OldValues { get; set; } = new List<Dictionary<string, object>>();

        // Collection of all NewValues JSON dictionaries in this transaction
        public List<Dictionary<string, object>> NewValues { get; set; } = new List<Dictionary<string, object>>();

        // ⭐️ NEW: Lists to show all tables and actions involved in the group ⭐️
        public List<string> AffectedTables { get; set; } = new List<string>();
        public List<string> Actions { get; set; } = new List<string>();

        // Representative data (can be the latest or the first log entry's data)
        public DateTime Timestamp { get; set; }
        public UserReadDto? User { get; set; }
    }


}
