using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.MixMatchPromotion.Dto;

namespace CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill.Dto
{
    public class MixMatchBillHeaderWriteDto
    {

        [Required(ErrorMessage = "Total Bill Name is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Total Bill Name cannot start or end with a space.")]
        [MaxLength(200, ErrorMessage = "Total Bill Name cannot exceed 200 characters.")]
        public string TotalBillName { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public short Priority { get; set; }

        [Required(ErrorMessage = "Threshold is required.")]
        public decimal Threshold { get; set; }

        [Required(ErrorMessage = "Mix and Match Details is required.")]
        public List<MixMatchBillDetailWriteDto>? MixMatchBillDetails { get; set; }

        [Required(ErrorMessage = "Store Code is required.")]
        public List<MixMatchBillStoreMapWriteDto>? MixMatchBillStoreMaps { get; set; }



    }
}
