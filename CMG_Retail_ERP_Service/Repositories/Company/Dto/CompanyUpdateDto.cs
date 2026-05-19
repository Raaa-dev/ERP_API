using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Company.Dto
{
    public class CompanyUpdateDto
    {

        [Required(ErrorMessage = "Company name (EN) is required.")]
        public string CompanyNameEn { get; set; } = null!;

        [Required(ErrorMessage = "Company address (EN) is required.")]
        public string CompanyAddressEn { get; set; } = null!;

        [Required(ErrorMessage = "Company address (KH) is required.")]
        public string CompanyAddressKh { get; set; } = null!;

        [Required(ErrorMessage = "Phone number is required.")]
        // Worldwide phone number format (E.164 friendly)
        //[RegularExpression(@"^\+?[0-9\s\-]{7,20}$",
        //    ErrorMessage = "Invalid phone number format. Use digits, optional +, spaces or hyphens.")]
        public string PhoneNumber { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = null!;

        [Required]
        public bool IsActive { get; set; }

        [Required(ErrorMessage = "Tax registration number is required.")]
        public string TaxRegistrationNo { get; set; } = null!;

        [Required(ErrorMessage = "Finance system code is required.")]
        public string FinanceSystemCode { get; set; } = null!;

        [Required(ErrorMessage = "Currency is required.")]
        public int CurrencyId { get; set; }

        [Required(ErrorMessage = "Tax retail ID is required.")]
        public int TaxRetailId { get; set; }

        [Required(ErrorMessage = "Tax cost ID is required.")]
        public int TaxCostId { get; set; }

        [Required(ErrorMessage = "Company name (KH) is required.")]
        public string CompanyNameKh { get; set; } = null!;

        [Required(ErrorMessage = "Country is required.")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "State/Province is required.")]
        public int StateProvinceId { get; set; }
    }
}
