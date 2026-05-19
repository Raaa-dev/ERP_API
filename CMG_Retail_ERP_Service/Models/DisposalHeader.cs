using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class DisposalHeader
{
    public int Id { get; set; }

    public string DisposalNumber { get; set; } = null!;

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    public int DivisionId { get; set; }

    public int? ReasonCodeId { get; set; }

    public string? Remark { get; set; }

    public string Status { get; set; } = null!;

    public int? SupplierId { get; set; }

    public int? SupplierContractId { get; set; }

    public int? CreatedByUserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? UpdatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<DisposalDetail> DisposalDetails { get; set; } = new List<DisposalDetail>();

    public virtual ItemDivision Division { get; set; } = null!;

    public virtual ReasonCodeMaster? ReasonCode { get; set; }

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual SupplierMaster? Supplier { get; set; }

    public virtual SupplierContractMaster? SupplierContract { get; set; }

    public virtual UserMaster? UpdatedByUser { get; set; }
}
