using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ImportLog.Dto
{
    public class ImportLogWriteDto
    {
        public int Id { get; set; }

        public string FileName { get; set; } = null!;

        public string? FilePath { get; set; }


        public bool ImportStatus { get; set; }

        public string? ErrorLogs { get; set; }

        public string? ErrorFilePath { get; set; }

        public string? SuccessFilePath { get; set; }

        public int? TotalRows { get; set; }


    }
}
