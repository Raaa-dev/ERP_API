using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.DeliveryLocationMaster.Dto
{
    public class DeliveryLocationWriteDto
    {
        [Required(ErrorMessage = "Location Name is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Location Name cannot start or end with a space.")]
        public string LocationName { get; set; } = null!;

        public string? AddressEn { get; set; }

        public string? AddressKh { get; set; }

        public bool? IsActive { get; set; } = true;


    }
}
