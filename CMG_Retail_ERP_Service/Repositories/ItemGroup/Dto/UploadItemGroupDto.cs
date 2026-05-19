using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemGroup.Dto
{
    public class UploadItemGroupDto
    {
        public string? ItemCode { get; set; }

    }

    public class ImportItemGroupErrorRow
    {
        public int? RowNumber { get; set; }
        public string? ItemCode { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
