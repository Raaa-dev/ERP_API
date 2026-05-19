using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto;

namespace CMG_Retail_ERP_Service.Repositories.GoodReturnCollection.Dto
{
    public class GoodReturnCollectionDetailWriteDto
    {

        /// <summary>
        /// COLLECT, EXCHANGE
        /// 
        ///         1.	Collect: Supplier agree to collect.
        /// 2.	Exchange: Supplier agree to exchange.
        /// </summary>
        //[RegularExpression(
        //   "^(COLLECT|EXCHANGE)$",
        //   ErrorMessage = "Collection Method must be one of: COLLECT, EXCHANGE."
        //)]
        //[Required(ErrorMessage = "Collect Method is required.")]
        //public string CollectMethod { get; set; } = null!;


        [Required(ErrorMessage = "Good Return Detail ID is required.")]
        public int GrnDetailId { get; set; }

        /// <summary>
        /// Only field for collect goods
        /// </summary>
        [Range(1, 1000000, ErrorMessage = "Collect quantity must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "Collect quantity is required.")]
        public decimal CollectQty { get; set; }

        public string? BatchNo { get; set; }

        public DateOnly? ExpiryDate { get; set; }



    }
}
