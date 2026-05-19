using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class ItemMasterFilterDto
    {
        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }

        public string? ItemBarcode { get; set; }

        public int? DivisionId { get; set; }
        public int? DepartmentId { get; set; }

        public int? SubCategoryId { get; set; }

        public int? SegmentId { get; set; }

        public int? BrandId { get; set; }

        public int? UomId { get; set; }

        public bool? IsPosControlBatch { get; set; }

        public bool? IsReturnable { get; set; }

        public string? InventoryType { get; set; }

        public string? MerchandiseType { get; set; }

        public string? ItemType { get; set; }

        public string? BatchControlItem { get; set; }

        public bool? IsOnline { get; set; }

        public bool? IsDeliveryMart { get; set; }

        public bool? IsOrdering {  get; set; }

        public bool? IsSelling { get; set; }

        public int? StoreId { get; set; }

        public string? StoreCode { get; set; }

        public List<int>? MultiStoreId { get; set; }

        public int? SupplierId { get; set; }

        public int? SupplierContractId { get; set; }

        public string? Status { get; set; }

        public bool? IsNotSyncPos { get; set; }

        public DateOnly? CreatedDateStart { get; set; }

        public DateOnly? CreatedDateEnd { get; set; }

        public DateOnly? CreatedDate { get; set; }

        public bool? IsExcludeSupplier { get; set; } = false;


    }
}
