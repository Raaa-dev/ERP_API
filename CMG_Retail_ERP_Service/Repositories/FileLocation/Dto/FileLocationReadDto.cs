using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.FileLocation.Dto
{
    public class FileLocationReadDto
    {
        public int Id { get; set; }

        public string? FilePath { get; set; }


        public string? FileType { get; set; }

        public string? FileLink { get; set; }

        public int RefId { get; set; }

        public string? Location { get; set; }

        public DateTime? CreatedAt { get; set; }


    }

    public class AppSettings
    {
        public string BaseUrl { get; set; }
    }

}
