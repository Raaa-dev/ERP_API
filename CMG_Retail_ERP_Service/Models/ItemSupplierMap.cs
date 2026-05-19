using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ItemSupplierMap
{
    public int Id { get; set; }

    public int SupplierContractId { get; set; }

    public int ItemId { get; set; }

    public int SupplierId { get; set; }

    /// <summary>
    /// To input the item unit cost excluding tax that is agreed by the supplier.
    /// </summary>
    public decimal UnitCostExclTax { get; set; }

    public bool IsPrimary { get; set; }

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
    /// Auto populate from supplier
    /// </summary>
    public int? PurchaseTaxId { get; set; }

    /// <summary>
    /// Formula:
    /// Unit Cost Incl. Tax = (Unit Cost Excl. Tax + (Unit Cost Excl. Tax * Purchase Tax Rate))
    /// </summary>
    public decimal UnitCostInclTax { get; set; }

    /// <summary>
    /// Auto populate from supplier
    /// </summary>
    public decimal PurchaseTaxRatePercentage { get; set; }

    /// <summary>
    /// Auto generate from unit_cost_incl_tax
    /// </summary>
    public decimal UnitCostExclTax2dp { get; set; }

    /// <summary>
    /// Auto generate from unit_cost_excl_tax
    /// </summary>
    public decimal UnitCostInclTax2dp { get; set; }

    public int StoreId { get; set; }

    public int? CostChangeId { get; set; }

    public string? CostChangeType { get; set; }

    public virtual CostChangeHeader? CostChange { get; set; }

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ICollection<ItemMaster> ItemMasters { get; set; } = new List<ItemMaster>();

    public virtual ICollection<ItemStoreMap> ItemStoreMaps { get; set; } = new List<ItemStoreMap>();

    public virtual TaxMaster? PurchaseTax { get; set; }

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual SupplierMaster Supplier { get; set; } = null!;

    public virtual SupplierContractMaster SupplierContract { get; set; } = null!;
}
