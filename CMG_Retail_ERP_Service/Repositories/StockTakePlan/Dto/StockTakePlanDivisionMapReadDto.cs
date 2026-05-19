using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StockTakePlan.Dto
{
    public class StockTakePlanDivisionMapReadDto
    {
        public int Id { get; set; }

        public int DivisionId { get; set; }

        public int StockTakePlanId { get; set; }

        public ItemDivisionReadDto? Division { get; set; }


    }
}
