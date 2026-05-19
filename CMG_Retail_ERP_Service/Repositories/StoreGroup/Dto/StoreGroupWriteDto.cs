using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.StoreGroup.Dto
{
    public class StoreGroupWriteDto
    {
        [StringLength(2, MinimumLength = 1, ErrorMessage = "Store Group Code must be between 1 and 2 characters.")]
        public string StoreGroupCode { get; set; } = null!;

        public string StoreGroupName { get; set; } = null!;

        public bool IsActive { get; set; }
    }
}
