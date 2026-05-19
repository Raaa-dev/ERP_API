using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Supplier.Dto
{
    public class SupplierWriteDto
    {
        [StringLength(150, ErrorMessage = "Supplier Name English must not exceed 150 characters.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Supplier Name English cannot start or end with a space.")]
        [Required(ErrorMessage = "Supplier Name English is required.")]

        public string SupplierNameEn { get; set; } = null!;

        [StringLength(150, ErrorMessage = "Supplier Name Khmer must not exceed 150 characters.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Supplier Name Khmer cannot start or end with a space.")]
        [Required(ErrorMessage = "Supplier Name Khmer is required.")]

        public string SupplierNameKh { get; set; } = null!;

        /// <summary>
        /// TRADE,NON_TRADE
        /// </summary>
        [RegularExpression(
            "^(TRADE|NON_TRADE)$",
            ErrorMessage = "Supplier Type must be one of: TRADE, NON_TRADE."
        )]
        [Required(ErrorMessage = "Supplier Type is required.")]
        public string SupplierType { get; set; } = null!;



        /// <summary>
        /// LOCAL, INDENT
        /// </summary>
        [RegularExpression(
            "^(LOCAL|INDENT)$",
            ErrorMessage = "Supplier Source must be one of: LOCAL, INDENT."
        )]
        [Required(ErrorMessage = "Supplier Source is required.")]
        public string SupplierSource { get; set; } = null!;


        [Required(ErrorMessage = "Is Tax Supplier is required.")]
        public bool IsTaxSupplier { get; set; }

        [StringLength(50, ErrorMessage = "Tax Registration No must not exceed 150 characters.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Tax Registration No cannot start or end with a space.")]
        public string? TaxRegistrationNo { get; set; }

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Contact Person cannot start or end with a space.")]
        [StringLength(50, ErrorMessage = "Contact Person must not exceed 50 characters.")]
        public string? ContactPerson { get; set; }


        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Position cannot start or end with a space.")]
        [StringLength(50, ErrorMessage = "Position must not exceed 50 characters.")]
        public string? Position { get; set; }


        [RegularExpression(
            @"^0\d{8,9}$",
            ErrorMessage = "Invalid Cambodia phone number."
        )]
        public string? PhoneNumber { get; set; }

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Email cannot start or end with a space.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(50, ErrorMessage = "Email must not exceed 50 characters.")]

        public string? Email { get; set; }


        [Required(ErrorMessage = "Country ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Country ID must be positive.")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "City ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "City ID must be positive.")]
        public int StateProvinceId { get; set; }

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Postcode cannot start or end with a space.")]
        [StringLength(20, ErrorMessage = "Email must not exceed 20 characters.")]
        public string? Postcode { get; set; }


        [StringLength(300, ErrorMessage = "Address English must not exceed 300 characters.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Address English cannot start or end with a space.")]
        [Required(ErrorMessage = "Address English is required.")]
        public string AddressEn { get; set; } = null!;


        [StringLength(300, ErrorMessage = "Address Khmer must not exceed 300 characters.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Address Khmer cannot start or end with a space.")]
        [Required(ErrorMessage = "Address Khmer is required.")]
        public string AddressKh { get; set; } = null!;




        /// <summary>
        /// CASH, BANK_TRANSFER, VOUCHER, CREDIT_CARD, SALES_ON_CREDIT, CHEQUE, OTHER
        /// •	Cash
        /// •	Bank Transfer
        /// •	Voucher
        /// •	Credit Card
        /// •	Sales on Credit
        /// •	Cheque
        /// •	Other
        /// </summary>
        [RegularExpression(
            "^(CASH|BANK_TRANSFER|VOUCHER|CREDIT_CARD|SALES_ON_CREDIT|CHEQUE|OTHER)$",
            ErrorMessage = "Payment Method must be one of: CASH, BANK_TRANSFER, VOUCHER, CREDIT_CARD, SALES_ON_CREDIT, CHEQUE, OTHER."
        )]
        //[Required(ErrorMessage = "Payment Method is required.")]
        public string? PaymentMethod { get; set; }

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Supplier Bank Code cannot start or end with a space.")]
        public string? SupplierBankCode { get; set; }

        
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Supplier Bank Account No cannot start or end with a space.")]
        [StringLength(50, ErrorMessage = "Supplier Bank Branch Code must not exceed 50 characters.")]
        public string? SupplierBankAccountNo { get; set; }

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Supplier Bank Branch Code cannot start or end with a space.")]
        [StringLength(50, ErrorMessage = "Supplier Bank Branch Code must not exceed 50 characters.")]
        public string? SupplierBankBranchCode { get; set; }

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Supplier Bank Swift Code cannot start or end with a space.")]
        [StringLength(50, ErrorMessage = "Supplier Bank Swift Code must not exceed 50 characters.")]
        public string? SupplierBankSwiftCode { get; set; }

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Beneficiary Name cannot start or end with a space.")]
        [StringLength(50, ErrorMessage = "Beneficiary Name must not exceed 50 characters.")]
        public string? BeneficiaryName { get; set; }


        [Required(ErrorMessage = "Is Landing Cost Factor is required.")]
        public bool IsLandingCostFactor { get; set; }

        //public bool? IsAllowTelegram { get; set; } = false;

        //public bool? IsAllowEmail { get; set; } = false;

        [RegularExpression(
            "^(PRINT_ONLY|TELEGRAM|EMAIL)$",
            ErrorMessage = "PO Send Method must be one of: PRINT_ONLY, TELEGRAM or EMAIL."
        )]
        public string? PoSendMethod { get; set; }



        [Required(ErrorMessage = "Currency ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Currency ID must be positive.")]
        public int CurrencyId { get; set; }

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Notification Email cannot start or end with a space.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string? NotificationEmail { get; set; }

        [RegularExpression(
            @"^0\d{8,9}$",
            ErrorMessage = "Invalid Cambodia phone number."
        )]
        public string? TelegramPhoneNumber { get; set; }


        public bool? IsActive { get; set; } = true;

    }
}
