using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CreditTermMaster
{
    public int Id { get; set; }

    public string CreditTermCode { get; set; } = null!;

    public string CreditTermDescription { get; set; } = null!;

    public short CreditDays { get; set; }

    public bool IsActive { get; set; }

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
    /// INVOICE, IMMEDIATELY, WEEKLY, MONTHLY, CONSIGNMENT
    /// </summary>
    public string BillCycle { get; set; } = null!;

    public virtual ICollection<CustomerMaster> CustomerMasters { get; set; } = new List<CustomerMaster>();

    public virtual ICollection<InvoiceMatchingHeader> InvoiceMatchingHeaders { get; set; } = new List<InvoiceMatchingHeader>();

    public virtual ICollection<SupplierContractMaster> SupplierContractMasters { get; set; } = new List<SupplierContractMaster>();
}
