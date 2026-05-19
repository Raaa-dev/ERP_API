using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class LandingCostAllocationDetail
{
    public int Id { get; set; }

    public int LandingCostAllocationId { get; set; }

    public int SupplierContractId { get; set; }

    public int LandingCostFactorId { get; set; }

    public decimal Amount { get; set; }

    public int SupplierId { get; set; }

    public virtual LandingCostAllocationHeader LandingCostAllocation { get; set; } = null!;

    public virtual LandingCostFactor LandingCostFactor { get; set; } = null!;

    public virtual SupplierMaster Supplier { get; set; } = null!;

    public virtual SupplierContractMaster SupplierContract { get; set; } = null!;
}
