using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Country.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StateProvince.Dto
{
    public class StateProvinceReadDto
    {
        public int Id { get; set; }
        public string? StateCode { get; set; }
        public string? StateName { get; set; }
        public bool IsActive { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedByUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int CountryId { get; set; }
        public virtual CountryReadDto Country { get; set; } = null!;
        public virtual UserReadDto? CreatedByUser { get; set; }
        public virtual UserReadDto? UpdatedByUser { get; set; }
    }
}
