using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.UOM.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
        public class ItemComponentReadDto
        {
            public int Id { get; set; }

            /// <summary>
            /// -- parent (the master item)
            /// </summary>
            public int ItemId { get; set; }

            /// <summary>
            /// -- child (general item)
            /// </summary>

            public int ComponentItemId { get; set; }

            public decimal RequiredQty { get; set; }

            /// <summary>
            /// POSTPACK, BUNDLE, BOM
            /// </summary>
            public string ComponentType { get; set; } = null!;

            public ItemInnerReadDto ComponentItem { get; set; } = null!;


            /// <summary>
            /// Auto-populated from the JWT sub claim during API transaction.
            /// </summary>
            public int? CreatedByUserId { get; set; }

            /// <summary>
            /// Auto-populated from the JWT sub claim during API transaction.
            /// </summary>
            public DateTime? CreatedAt { get; set; }

            /// <summary>
            /// Auto-populated from the JWT sub claim during API transaction.
            /// </summary>
            public int? UpdatedByUserId { get; set; }

            /// <summary>
            /// Auto-populated from the JWT sub claim during API transaction.
            /// </summary>
            public DateTime? UpdatedAt { get; set; }


        }

        public class ItemInnerReadDto
        {
            public int Id { get; set; }

            public string ItemCode { get; set; } = null!;

            public string ItemDescriptionEn { get; set; } = null!;

            public string ItemDescriptionKh { get; set; } = null!;

            public int UomId { get; set; }

            public UOMReadDto Uom { get; set; }

            public decimal? QtyOnHand { get; set; }


        }




}
