using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Customer.Dto
{
    public class CustomerUpdateDto
    {
        [Required(ErrorMessage = "Customer Id is required.")]
        public int Id { get; set; }
        [Required(ErrorMessage = "Customer Name (English) is required.")]
        public string CustomerNameEn { get; set; } = null!;

        [Required(ErrorMessage = "Customer Name (Khmer) is required.")]
        public string CustomerNameKh { get; set; } = null!;

        [Required(ErrorMessage = "Currency is required.")]
        public int CurrencyId { get; set; }

        [Required(ErrorMessage = "Customer Type is required.")]
        public string CustomerType { get; set; } = null!;

        [Required(ErrorMessage = "Customer Group is required.")]
        public string CustomerGroup { get; set; } = null!;

        [Required(ErrorMessage = "Customer Source is required.")]
        public string CustomerSource { get; set; } = null!;



        // ---------------------- ACCOUNTING ID ----------------------
        [Required(ErrorMessage = "Accounting Customer ID is required.")]
        public string AccountingCustomerId { get; set; } = null!;


        // ---------------------- SUPPLIER SECTION (ONLY IF Supplier Rebate) ----------------------
        //[Required(ErrorMessage = "Supplier is required.")]
        public int? SupplierId { get; set; }
        //[Required(ErrorMessage = "Supplier Contract is required.")]
        public int? SupplierContractId { get; set; }


        // ---------------------- CREDIT TERM ----------------------
        [Required(ErrorMessage = "Credit Term is required.")]
        public int CreditTermId { get; set; }


        // ---------------------- TAX SETTING ----------------------
        [Required(ErrorMessage = "Tax setting is required.")]
        public bool IsTaxCustomer { get; set; }

        //[Required(ErrorMessage = "Tax Registration Number is required.")]
        public string? TaxRegistrationNo { get; set; }

        [Required(ErrorMessage = "Tax Exempted flag is required.")]
        public bool IsTaxExempted { get; set; }

        //[Required(ErrorMessage = "Tax Exemption Certificate Number is required.")]
        public string? TaxExemptionCertificateNo { get; set; }


        // ---------------------- ADDRESS ----------------------
        [Required(ErrorMessage = "Country is required.")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "State/Province is required.")]
        public int StateProvinceId { get; set; }

        [Required(ErrorMessage = "Postcode is required.")]
        public string Postcode { get; set; } = null!;

        [Required(ErrorMessage = "Address (English) is required.")]
        public string AddressEn { get; set; } = null!;

        [Required(ErrorMessage = "Address (Khmer) is required.")]
        public string AddressKh { get; set; } = null!;


        // ---------------------- CONTACT ----------------------
        public string? ContactPerson { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [Required(ErrorMessage = "Email is required.")]
        public string Email { get; set; } = null!;

        public string? ContactNumber { get; set; }


        // ---------------------- PAYMENT DETAIL ----------------------
        public string? PaymentMethod { get; set; }
        public string? CustomerBankCode { get; set; }
        public string? CustomerAccountBankNo { get; set; }
        public string? CustomerAccountBranchCode { get; set; }
        public string? CustomerBankSwiftCode { get; set; }
        public bool IsActive { get; set; }
    }
}
