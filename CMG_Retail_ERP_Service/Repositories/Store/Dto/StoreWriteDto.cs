using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Store.Dto
{
    public class StoreWriteDto
    {
        //[Required(ErrorMessage = "Store Code is required.")]
        //public string StoreCode { get; set; } = null!;

        [Required(ErrorMessage = "Store Name (English) is required.")]
        public string StoreNameEn { get; set; } = null!;

        [Required(ErrorMessage = "Store Group is required.")]
        public int StoreGroupId { get; set; }

        [Required(ErrorMessage = "State/Province is required.")]
        public int? StateProvinceId { get; set; }

        [Required(ErrorMessage = "Country is required.")]
        public int CountryId { get; set; }

        // NOT REQUIRED
        public string? PhoneNumber { get; set; }

        // NOT REQUIRED
        public string? Email { get; set; }

        [Required(ErrorMessage = "Active status is required.")]
        public bool IsActive { get; set; }

        [Required(ErrorMessage = "Company is required.")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Store Short Name is required.")]
        public string StoreShortName { get; set; } = null!;

        [Required(ErrorMessage = "Finance System Code is required.")]
        public string FinanceSystemCode { get; set; } = null!;

        [Required(ErrorMessage = "Store Address (English) is required.")]
        public string StoreAddressEn { get; set; } = null!;

        [Required(ErrorMessage = "Store Address (Khmer) is required.")]
        public string StoreAddressKh { get; set; } = null!;

        [Required(ErrorMessage = "Store Name (Khmer) is required.")]
        public string StoreNameKh { get; set; } = null!;

        [Required(ErrorMessage = "Store Type is required.")]
        public string StoreType { get; set; } = null!;

        [Required(ErrorMessage = "Tax Registration Number is required.")]
        public string TaxRegistrationNo { get; set; } = null!;

        public DateOnly? DateOpened { get; set; }

        [Required(ErrorMessage = "Postcode is required.")]
        public string Postcode { get; set; } = null!;

        // NOT REQUIRED
        public int? StoreManagerUserId { get; set; }

        [Required(ErrorMessage = "Scanning Store status is required.")]
        public bool IsScanningStore { get; set; }
    }

}
