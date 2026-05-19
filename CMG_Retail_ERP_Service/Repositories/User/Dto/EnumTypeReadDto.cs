using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.User.Dto
{
    public class EnumTypeReadDto
    {
        public int Id { get; set; }

        public string? EnumName { get; set; }

        public string? EnumValue { get; set; }
    }
}
