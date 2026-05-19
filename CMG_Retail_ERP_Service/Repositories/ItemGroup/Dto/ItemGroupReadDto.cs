using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ItemGroup.Dto
{
    public class ItemGroupReadDto
    {
        public int Id { get; set; }

        public string ItemGroupId { get; set; } = null!;

        public bool IsActive { get; set; }

        public string ItemGroupName { get; set; } = null!;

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

        public UserReadDto? CreatedByUser { get; set; }
        public UserReadDto? UpdatedByUser { get; set; }

        public List<ItemGroupDetailReadDto>? ItemGroupDetails { get; set; }



    }
}
