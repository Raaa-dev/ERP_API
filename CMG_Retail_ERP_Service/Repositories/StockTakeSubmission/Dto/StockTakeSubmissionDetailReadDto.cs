using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StockTakeSubmission.Dto
{
    public class StockTakeSubmissionDetailReadDto
    {
        public int Id { get; set; }

        public int StockTakeSubmissionId { get; set; }

        public int ItemId { get; set; }

        public decimal Qty { get; set; }

        public ItemMasterReadDto Item { get; set; } = null!;

        public ItemDivisionReadDto Division { get; set; } = null!;


    }
}
