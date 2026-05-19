using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseOrder.Dto;

namespace CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto
{
    public class GoodReceivingDetailReadDto
    {
        public int Id { get; set; }

        public int GrId { get; set; }

        public int PoLineId { get; set; }

        public int ItemStoreId { get; set; }

        public decimal ReceivingQty { get; set; }

        public decimal? FocQty { get; set; }

        public string? BatchNo { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        public decimal PoOrderQty { get; set; }

        public decimal PoLineRemainingQty { get; set; }

        public decimal PoFocQty { get; set; }

        public decimal PoFocRemainingQty { get; set; }

        public int ItemId { get; set; }


        public ItemStoreMapReadDto? ItemStore { get; set; }

        public ItemMasterReadDto? Item { get; set; }

        public PurchaseOrderDetailReadDto? PoLine { get; set; }


    }
}
