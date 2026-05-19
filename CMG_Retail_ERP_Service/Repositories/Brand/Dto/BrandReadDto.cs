using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemSubCategory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Brand.Dto
{
    public class BrandReadDto
    {
        public int Id { get; set; }

        public int CountryId { get; set; }

        public string BrandCode { get; set; } = null!;

        public string BrandDescription { get; set; } = null!;

        public bool IsActive { get; set; }

        public BrandCountryReadDto Country { get; set; }
    }

    public class BrandCountryReadDto
    {
        public int Id { get; set; }

        public string CountryCode { get; set; }

        public string CountryName { get; set; }

    }
}
