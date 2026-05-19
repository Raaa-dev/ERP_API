using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ImportLog.Dto
{
    public class ImportLogReadDto
    {
        public int Id { get; set; }

        public string FileName { get; set; } = null!;

        public string? FilePath { get; set; }
        public int? CreatedByUserId { get; set; }

        public DateTime? CreatedAt { get; set; }

        public string? Message { get; set; }

        public string? Status { get; set; }

        public bool ImportStatus { get; set; }

        public string? ErrorLogs { get; set; }

        public string? ErrorFilePath { get; set; }

        public string? SuccessFilePath { get; set; }

        public int? TotalRows { get; set; }

        public DateTime? RejectedDate { get; set; }

        public DateTime? ApprovalDate { get; set; }
        
        public UserReadDto? CreatedByUser { get; set; }
    }
}
