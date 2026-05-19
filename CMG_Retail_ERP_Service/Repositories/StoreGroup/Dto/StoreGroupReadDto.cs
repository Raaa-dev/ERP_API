using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StoreGroup.Dto
{
    public class StoreGroupReadDto
    {
        public int Id { get; set; }

        /// <summary>
        /// Allow only 2 digits
        /// </summary>
        public string StoreGroupCode { get; set; } = null!;

        public string StoreGroupName { get; set; } = null!;

        public bool IsActive { get; set; }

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

        public virtual UserReadDto? CreatedByUser { get; set; }


        public virtual UserReadDto? UpdatedByUser { get; set; }
    }
}
