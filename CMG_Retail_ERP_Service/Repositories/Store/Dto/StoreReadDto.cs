using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.Country.Dto;
using CMG_Retail_ERP_Service.Repositories.StateProvince.Dto;
using CMG_Retail_ERP_Service.Repositories.StoreGroup.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Store.Dto
{
    public class StoreReadDto
    {
        public int Id { get; set; }

        public string StoreCode { get; set; } = null!;

        public string StoreNameEn { get; set; } = null!;

        public int StoreGroupId { get; set; }

        public int? StateProvinceId { get; set; }

        public int CountryId { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }

        public bool IsActive { get; set; }

        public int CompanyId { get; set; }

        public string StoreShortName { get; set; } = null!;

        public string FinanceSystemCode { get; set; } = null!;

        public string StoreAddressEn { get; set; } = null!;

        public string StoreAddressKh { get; set; } = null!;

        public string StoreNameKh { get; set; } = null!;

        public string StoreType { get; set; } = null!;

        public string TaxRegistrationNo { get; set; } = null!;

        public DateOnly? DateOpened { get; set; }

        public string Postcode { get; set; } = null!;

        public int? StoreManagerUserId { get; set; }

        public bool IsScanningStore { get; set; }

        public int? CreatedByUserId { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? UpdatedByUserId { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public virtual CompanyReadDto Company { get; set; } = null!;

        public virtual CountryReadDto Country { get; set; } = null!;

        public virtual UserReadDto? CreatedByUser { get; set; }

        public virtual StateProvinceReadDto? StateProvince { get; set; }

        public virtual StoreGroupReadDto StoreGroup { get; set; } = null!;

        public virtual UserReadDto? StoreManagerUser { get; set; }

        public virtual UserReadDto? UpdatedByUser { get; set; }

    }
}
