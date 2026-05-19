using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Currency.Dto
{
    public class CurrencyReadDto
    {
        public int Id { get; set; }
        public string CurrencyCode { get; set; } = null!;
        public string CurrencyDescription { get; set; } = null!;
        public string CurrencySymbol { get; set; } = null!;
        public bool IsBaseCurrency { get; set; }

        public bool IsUsed { get; set; }

        public bool IsActive { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedByUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public virtual UserReadDto? CreatedByUser { get; set; }
        public virtual UserReadDto? UpdatedByUser { get; set; }
    }
}
