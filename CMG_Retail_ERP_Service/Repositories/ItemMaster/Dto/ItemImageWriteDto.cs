using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class ItemImageWriteDto
    {
        //[Required(ErrorMessage = "File Location Id is required.")]
        //[Range(1, int.MaxValue, ErrorMessage = "File Location id must be positive.")]
        //public int? FileLocationId { get; set; }

        [Required(ErrorMessage = "Item Id is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Item Id must be positive.")]
        public int? ItemId { get; set; }

        [Required(ErrorMessage = "Image is required.")]
        [AllowedExtensions(new string[] { ".jpg", ".jpeg", ".png" })]
        [MaxLength(1, ErrorMessage = "Only 1 image allowed.")]
        public List<IFormFile> Image { get; set; }

        [Required(ErrorMessage = "Is Primary is required.")]
        public bool? IsPrimary { get; set; }


    }
}
