using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill.Dto;
using Microsoft.AspNetCore.Http;

namespace CMG_Retail_ERP_Service.Repositories.Voucher.Dto
{
    public class VoucherHeaderWriteDto
    {
        [Required(ErrorMessage = "Voucher Name is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Voucher Name cannot start or end with a space.")]
        [MaxLength(200, ErrorMessage = "Voucher Name cannot exceed 200 characters.")]
        public string VoucherName { get; set; } = null!;

        /// <summary>
        /// Voucher discount value. dollar only no percentage allow
        /// </summary>
        [Required(ErrorMessage = "Voucher Value is required.")]
        public decimal VoucherValue { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }


        [Required(ErrorMessage = "Store Code is required.")]
        public List<VoucherStoreMapWriteDto>? VoucherStoreMaps { get; set; }


    }
}
