using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Brand.Dto
{
    public class BrandWriteDto
    {
        [Required(ErrorMessage = "Country ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Country ID must be positive.")]
        public int CountryId { get; set; }

        //[Required(ErrorMessage = "Brand Code is required.")]
        //public string BrandCode { get; set; } = null!;

        [Required(ErrorMessage = "Brand Description is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Description cannot start or end with a space.")]
        public string BrandDescription { get; set; } = null!;

        public bool? IsActive { get; set; } = true;
    }
}
