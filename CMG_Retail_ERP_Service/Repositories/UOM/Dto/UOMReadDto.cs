using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.UOM.Dto
{
    public class UOMReadDto
    {
        public int Id { get; set; }

        public string UomCode { get; set; } = null!;

        public string UomDescription { get; set; } = null!;

        public decimal QtyPerCase { get; set; }

        public bool IsActive { get; set; }
    }
}
