using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.CreditTerm.Dto
{
    public class CreditTermReadDto
    {
        public int Id { get; set; }

        public string CreditTermCode { get; set; } = null!;

        public string CreditTermDescription { get; set; } = null!;

        public short CreditDays { get; set; }

        public bool IsActive { get; set; }

        public string BillCycle { get; set; } = null!;

    }
}
