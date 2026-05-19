using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Exceptions;

namespace CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto
{

    [DateRangeValidation(
        nameof(ContractEffectiveStartDate),
        nameof(ContractEffectiveEndDate),
        MaxYearsAhead = 10,
        AllowPast = false
    )]
    public class SupplierContractWriteDto
    {
        [Required(ErrorMessage = "Supplier ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Supplier ID must be positive.")]
        public int SupplierId { get; set; }

        /// <summary>
        /// DIRECT_PURCHASE,CONSIGNMENT
        /// </summary>
        [RegularExpression(
            "^(DIRECT_PURCHASE|CONSIGNMENT)$",
            ErrorMessage = "Contract Type must be one of: DIRECT_PURCHASE,CONSIGNMENT."
        )]
        [Required(ErrorMessage = "Contract Type is required.")]
        public string ContractType { get; set; } = null!;

        [Required(ErrorMessage = "Credit Term ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Credit Term ID must be positive.")]
        public int CreditTermId { get; set; }

        [Required(ErrorMessage = "Contract Effective Start Date is required.")]
        public DateOnly ContractEffectiveStartDate { get; set; }

        [Required(ErrorMessage = "Contract Effective End Date is required.")]
        public DateOnly ContractEffectiveEndDate { get; set; }

        [Required(ErrorMessage = "Accounting Vendor ID is required.")]
        public string AccountingVendorId { get; set; } = null!;


        [Required(ErrorMessage = "Is Primary Contract is required.")]
        public bool IsPrimaryContract { get; set; }



        /// <summary>
        /// FIXED_MARGIN_PERCENTAGE
        /// •	Fixed Margin Percentage
        /// </summary>
        [RegularExpression(
            "^(FIXED_MARGIN_PERCENTAGE)$",
            ErrorMessage = "Margin Calculation Method must be one of: FIXED_MARGIN_PERCENTAGE."
        )]
        public string MarginCalculationMethod { get; set; } = "FIXED_MARGIN_PERCENTAGE";


        [Range(0, 100, ErrorMessage = "FixedMarginPercentage must be between 0 and 100.")]
        public decimal FixedMarginPercentage { get; set; }

        [Required(ErrorMessage = "Is Tax Supplier is required.")]
        public bool IsTaxSupplier { get; set; }

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Tax Registration No cannot start or end with a space.")]
        public string? TaxRegistrationNo { get; set; }

        /// <summary>
        /// Supplier item purchase cost tax rate with
        /// options available from tax master (Tax Input type)
        /// The item cost with tax calculation will be based on this setting.
        /// </summary>
        [Required(ErrorMessage = "Purchase Tax Rate ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Purchase Tax Rate ID must be positive.")]
        public int? PurchaseTaxRateId { get; set; }

        public bool? Monday { get; set; }

        public bool? Tuesday { get; set; }

        public bool? Wednesday { get; set; }

        public bool? Thursday { get; set; }

        public bool? Friday { get; set; }

        public bool? Saturday { get; set; }

        public bool? Sunday { get; set; }

        /// <summary>
        /// Start count from approved PO
        /// </summary>
        [Range(1, 365, ErrorMessage = "Order Leading Time must be between 1 and 365.")]
        public short OrderLeadingTime { get; set; }

        /// <summary>
        /// CURRENCY, QUANTITY
        /// </summary>
        [RegularExpression(
            "^(CURRENCY|QUANTITY)$",
            ErrorMessage = "Condition Type must be one of: CURRENCY, QUANTITY."
        )]
        public string? ConditionType { get; set; }

        /// <summary>
        /// To input the minimum buying limit value based on condition type:
        /// •	If selects “Currency” type, system expects input in currency (e.g., USD 500 minimum).
        /// •	If selects “Quantity” type, system expects input in units (e.g., 100 pcs minimum)
        /// </summary>
        [Range(1, 100000, ErrorMessage = "Minimum Buying Limit must be between 0 and 100000.")]
        public decimal? MinimumBuyingLimit { get; set; }

        /// <summary>
        /// Yes/No flag that determines whether supplier contract is returnable.
        /// </summary>
        [Required(ErrorMessage = "Is Returnable Supplier is required.")]
        public bool IsReturnableSupplier { get; set; }

        /// <summary>
        /// Yes/No flag that determines whether supplier will deliver items to warehouse.
        /// </summary>
        [Required(ErrorMessage = "Is Delivery To Warehouse is required.")]
        public bool IsDeliveryToWarehouse { get; set; }

        public bool? IsActive { get; set; } = true;
    }
}
