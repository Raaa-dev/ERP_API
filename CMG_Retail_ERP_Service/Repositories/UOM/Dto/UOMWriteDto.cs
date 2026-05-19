using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.UOM.Dto
{
    public class UOMWriteDto
    {
        //[Required(ErrorMessage = "UOM Code is required.")]
        //public string UomCode { get; set; } = null!;

        [Required(ErrorMessage = "UOM Description is required.")]
        [RegularExpression(
        @"^[^\s]$|^[^\s].*[^\s]$",
        ErrorMessage = "Description cannot start or end with a space.")]
        public string UomDescription { get; set; } = null!;

        //[Range(0.01, double.MaxValue, ErrorMessage = "Quantity Per Case must be greater than zero.")]
        //[Required(ErrorMessage = "Quantity Per Case is required.")]
        //public decimal QtyPerCase { get; set; }

        public bool? IsActive { get; set; } = true;
    }
}
