using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;

namespace CMG_Retail_ERP_Service.Repositories.PaymentMethod.Dto
{
    public class PaymentMethodReadDto
    {
        public int Id { get; set; }

        public string PaymentMethodCode { get; set; } = null!;

        public string PaymentMethodDescription { get; set; } = null!;

        public string PaymentMethodType { get; set; } = null!;

        public string? SalesChannel { get; set; }

        public int? CurrencyId { get; set; }

        public bool IsActive { get; set; }

        public CurrencyReadDto? Currency { get; set; }
    }
}
