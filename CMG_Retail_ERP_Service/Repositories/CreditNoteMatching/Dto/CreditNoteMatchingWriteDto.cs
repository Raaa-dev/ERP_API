using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.CreditNoteMatching.Dto
{
    public class CreditNoteMatchingWriteDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Store ID must be positive.")]
        [Required(ErrorMessage = "Store ID is required.")]
        public int StoreId { get; set; }


        [Range(1, int.MaxValue, ErrorMessage = "Good Return Collection ID must be positive.")]
        [Required(ErrorMessage = "Good Return Collection ID is required.")]
        public int GoodReturnCollectionId { get; set; }


        [Required(ErrorMessage = "Document Number is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Document Number cannot start or end with a space.")]
        public string DocumentNumber { get; set; } = null!;

        /// <summary>
        /// Date Finance performed CN matching.
        /// </summary>
        [Required(ErrorMessage = "Document Date is required.")]
        public DateOnly DocumentDate { get; set; }


        public DateOnly? DocumentReceivedDate { get; set; }

        /// <summary>
        /// Input total amount exclude tax based on supplier document.
        /// </summary>
        [Range(1, 1000000, ErrorMessage = "Amount must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "Amount is required.")]
        public decimal Amount { get; set; }

        /// <summary>
        /// Input tax amount based on supplier document.
        /// </summary>
        //[Range(1, 1000000, ErrorMessage = "Tax Amount must be greater than zero and below 1000000.")]
        //[Required(ErrorMessage = "Tax Amount is required.")]
        public decimal? TaxAmount { get; set; }

      
    }
}
