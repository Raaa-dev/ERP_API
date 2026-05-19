using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class GoodsReturnCollectionHeader
{
    public int Id { get; set; }

    /// <summary>
    /// A GRN can only be collected once.
    /// </summary>
    public int GoodReturnId { get; set; }

    /// <summary>
    /// Date the supplier came to collect (e.g., &apos;2025-11-04&apos;).
    /// </summary>
    public DateTime? CollectionDate { get; set; }

    /// <summary>
    /// User who performed the &apos;Perform Collect&apos; function.
    /// </summary>
    public int? CollectedByUserId { get; set; }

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

    /// <summary>
    /// DRAFTED, UPDATED
    /// 
    /// •	Drafted: User created return.
    /// •	Submitted: User submitted return for approve.
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// COLLECT, EXCHANGE
    /// 
    ///         1.	Collect: Supplier agree to collect.
    /// 2.	Exchange: Supplier agree to exchange.
    /// </summary>
    public string CollectMethod { get; set; } = null!;

    public decimal? TotalAmount { get; set; }

    public decimal? TotalTaxAmount { get; set; }

    public decimal? TotalAmtInclTax { get; set; }

    public int? TaxId { get; set; }

    public decimal? TaxRatePercentage { get; set; }

    public int SupplierId { get; set; }

    public int SupplierContractId { get; set; }

    public int StoreId { get; set; }

    public int DivisionId { get; set; }

    public int CompanyId { get; set; }

    public virtual UserMaster? CollectedByUser { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<CreditNoteMatchingHeader> CreditNoteMatchingHeaders { get; set; } = new List<CreditNoteMatchingHeader>();

    public virtual ItemDivision Division { get; set; } = null!;

    public virtual GoodsReturnHeader GoodReturn { get; set; } = null!;

    public virtual ICollection<GoodsReturnCollectionDetail> GoodsReturnCollectionDetails { get; set; } = new List<GoodsReturnCollectionDetail>();

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual SupplierMaster Supplier { get; set; } = null!;

    public virtual SupplierContractMaster SupplierContract { get; set; } = null!;

    public virtual TaxMaster? Tax { get; set; }

    public virtual UserMaster? UpdatedByUser { get; set; }
}
