using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace CMG_Retail_ERP_Service.Repositories.FileLocation.Dto
{
    public class FileLocationWriteDto
    {
        [Required(ErrorMessage = "Ref Id is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Ref ID must be positive.")]
        public int? RefId { get; set; }

        [Required(ErrorMessage = "File Path is required.")]
        public string? FilePath { get; set; }

        [Required(ErrorMessage = "File is required.")]
        [AllowedExtensions(new string[] { ".jpg", ".jpeg", ".png", ".pdf"})]

        public List<IFormFile> File { get; set; }

    }
}
