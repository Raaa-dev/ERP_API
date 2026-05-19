using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.CreditTerm.Dto;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;
using CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.InvoiceMatching.Dto
{
    public class InvoiceMatchingHeaderReadDto
    {
        public int Id { get; set; }

        public string MatchNumber { get; set; } = null!;

        public int SupplierId { get; set; }

        public int CompanyId { get; set; }

        public int StoreId { get; set; }

        /// <summary>
        /// Auto populate from Supplier Master
        /// </summary>
        public int CurrencyId { get; set; }

        public int SupplierContractId { get; set; }

        /// <summary>
        /// DRAFTED, PENDING, COMPLETED_MATCHING, REJECTED
        /// </summary>
        public string Status { get; set; } = null!;

        /// <summary>
        /// LOCAL, INDENT
        /// </summary>
        public string SupplierType { get; set; } = null!;

        public int? CreditTermId { get; set; }

        /// <summary>
        /// AUTO, MANUAL
        /// </summary>
        public string? CreateMethod { get; set; }

        public decimal? TaxRatePercentage { get; set; }

        public decimal? InvoiceTotalAmtExclTax { get; set; }

        public decimal? InvoiceTotalTaxAmount { get; set; }

        public decimal? InvoiceTotalAmountInclTax { get; set; }

        public decimal? PfiTotalAmountExclTax { get; set; }

        public decimal? PfiTotalTaxAmount { get; set; }

        public decimal? PfiTotalAmountInclTax { get; set; }

        public string? Remark { get; set; }

        public int? TaxRateId { get; set; }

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

        public decimal? PfiInvAmountExclTax { get; set; }

        public decimal? PfiInvTaxAmount { get; set; }

        public decimal? PfiInvAmountInclTax { get; set; }

        /// <summary>
        /// GENERATED ALWAYS AS ((pfi_inv_amount_excl_tax - pfi_total_amount_excl_tax))
        /// </summary>
        public decimal? AdjustedAmount { get; set; }

        /// <summary>
        /// GENERATED ALWAYS AS (((pfi_inv_amount_excl_tax - pfi_total_amount_excl_tax) / NULLIF(pfi_total_amount_excl_tax, 0::numeric)))
        /// </summary>
        public decimal? TotalToleranceAmount { get; set; }

        /// <summary>
        /// GENERATED ALWAYS AS ((pfi_inv_amount_excl_tax - invoice_total_amt_excl_tax))
        /// </summary>
        public decimal? TotalVarianceAmount { get; set; }

        public CompanyReadDto Company { get; set; } = null!;

        public CreditTermReadDto? CreditTerm { get; set; }

        public CurrencyReadDto Currency { get; set; } = null!;

        public StoreReadDto Store { get; set; } = null!;

        public SupplierReadDto Supplier { get; set; } = null!;

        public SupplierContractReadDto SupplierContract { get; set; } = null!;

        public TaxReadDto? TaxRate { get; set; }
        public UserReadDto? CreatedByUser { get; set; }

        public UserReadDto? UpdatedByUser { get; set; }
        public List<InvoiceMatchingInvoiceReadDto>? InvoiceMatchingInvoices { get; set; }
        public List<InvoiceMatchingProformaInvoiceReadDto>? InvoiceMatchingProformaInvoices { get; set; }

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }


    }
}
