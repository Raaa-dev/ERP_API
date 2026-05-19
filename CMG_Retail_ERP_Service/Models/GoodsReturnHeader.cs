using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class GoodsReturnHeader
{
    public int Id { get; set; }

    /// <summary>
    /// System-generated unique return number.
    /// </summary>
    public string ReturnNumber { get; set; } = null!;

    public int SupplierId { get; set; }

    public int SupplierContractId { get; set; }

    public int StoreId { get; set; }

    public int? ApprovedByUserId { get; set; }

    public DateTime? ApprovalDate { get; set; }

    /// <summary>
    /// DRAFTED, SUBMITTED, REJECTED, APPROVED, COLLECTED
    /// 
    /// •	Drafted: User created return.
    /// •	Submitted: User submitted return for approve.
    /// •	Rejected: User rejected submit transaction.
    /// •	Approved: User rejected submit transaction.
    /// •	Collected: User update collected return.
    /// </summary>
    public string Status { get; set; } = null!;

    public int DivisionId { get; set; }

    public string? SupplierConfirmNote { get; set; }

    public int CompanyId { get; set; }

    public int? ReasonCodeId { get; set; }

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

    public DateTime? CollectedDate { get; set; }

    public int? CollectedByUserId { get; set; }

    public decimal? TotalReturnQty { get; set; }

    public decimal? TotalCollectedQty { get; set; }

    public virtual UserMaster? CollectedByUser { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<CreditNoteMatchingHeader> CreditNoteMatchingHeaders { get; set; } = new List<CreditNoteMatchingHeader>();

    public virtual ItemDivision Division { get; set; } = null!;

    public virtual ICollection<GoodsReturnCollectionHeader> GoodsReturnCollectionHeaders { get; set; } = new List<GoodsReturnCollectionHeader>();

    public virtual ICollection<GoodsReturnDetail> GoodsReturnDetails { get; set; } = new List<GoodsReturnDetail>();

    public virtual ReasonCodeMaster? ReasonCode { get; set; }

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual SupplierMaster Supplier { get; set; } = null!;

    public virtual SupplierContractMaster SupplierContract { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
