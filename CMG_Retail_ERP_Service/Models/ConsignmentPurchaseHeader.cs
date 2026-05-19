using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ConsignmentPurchaseHeader
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public int SupplierContractId { get; set; }

    /// <summary>
    /// Month and Year for the consolidation (e.g., &apos;202509&apos;).
    /// </summary>
    public string EomPeriod { get; set; } = null!;

    /// <summary>
    /// PENDING, UPDATED
    /// </summary>
    public string Status { get; set; } = null!;

    public decimal? TotalNetSales { get; set; }

    public decimal? TotalCommission { get; set; }

    public decimal? TotalAmountToBePay { get; set; }

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    public DateOnly? SaleDateFrom { get; set; }

    public DateOnly? SaleDateTo { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public DateOnly? UpdatedDate { get; set; }

    public decimal? TaxAmount { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual ICollection<ConsignmentPurchaseDetail> ConsignmentPurchaseDetails { get; set; } = new List<ConsignmentPurchaseDetail>();

    public virtual UserMaster? CreatedByNavigation { get; set; }

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual SupplierMaster Supplier { get; set; } = null!;

    public virtual SupplierContractMaster SupplierContract { get; set; } = null!;

    public virtual UserMaster? UpdatedByNavigation { get; set; }
}
