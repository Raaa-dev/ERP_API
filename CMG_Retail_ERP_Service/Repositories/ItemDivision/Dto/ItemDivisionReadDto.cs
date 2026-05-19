using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto
{
    public class ItemDivisionReadDto
    {
        public int Id { get; set; }

        public int? CompanyId { get; set; }

        public string DivisionCode { get; set; } = null!;

        public string DivisionDescription { get; set; } = null!;

        public bool IsActive { get; set; }

        public ItemDivisionCompanyReadDto Company { get; set; }
    }

    public class ItemDivisionCompanyReadDto
    {
        public int Id { get; set; }

        public string CompanyCode { get; set; } = null!;

        public string CompanyNameEn { get; set; } = null!;

        public string? CompanyNameKh { get; set; }

    }


}
