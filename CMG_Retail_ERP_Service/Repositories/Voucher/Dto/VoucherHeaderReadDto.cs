using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Voucher.Dto
{
    public class VoucherHeaderReadDto
    {
        public int Id { get; set; }

        public string VoucherName { get; set; } = null!;

        /// <summary>
        /// Voucher discount value. dollar only no percentage allow
        /// </summary>
        public decimal VoucherValue { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        /// <summary>
        /// &apos;Active&apos; or &apos;Inactive&apos;.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Auto generate
        /// </summary>
        public string VoucherId { get; set; } = null!;

        public int CompanyId { get; set; }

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

        public CostChangeCompanyReadDto Company { get; set; } = null!;

        public UserReadDto? CreatedByUser { get; set; }

        public UserReadDto? UpdatedByUser { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public List<VoucherDetailReadDto>? VoucherDetails { get; set; }

        public List<VoucherStoreMapReadDto>? VoucherStoreMaps { get; set; }

  
    }
}
