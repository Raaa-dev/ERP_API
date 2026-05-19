using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ItemSellingPriceMap
{
    public int Id { get; set; }

    public int ItemId { get; set; }

    /// <summary>
    /// To select the retail tax rate of the item.
    /// The available options are displayed based on Tax Master (Output Type)
    /// </summary>
    public int TaxRateId { get; set; }

    /// <summary>
    /// To input selling price, include tax, outlet price, wholesale, and delivery mart.
    /// </summary>
    public decimal PriceIncTax { get; set; }

    /// <summary>
    /// Formula: Price Exc. Tax = (Price Inc. Tax – (Price Inc. Tax * Retail Tax Rate))
    /// </summary>
    public decimal PriceExcTax { get; set; }

    /// <summary>
    /// Formula:
    /// Gross Margin = ((Price Inc. Tax – Unit Cost Excl. Tax) / Price Inc. Tax) * 100
    /// </summary>
    public decimal GrossMargin { get; set; }

    /// <summary>
    /// Formula: Net Margin = ((Price Exc. Tax – Unit Cost Excl. Tax) / Price Exc. Tax) * 100
    /// </summary>
    public decimal NetMargin { get; set; }

    public decimal SellPrice { get; set; }

    /// <summary>
    /// OUTLET_PRICE, WHOLESALE_PRICE, DELIVERY_MART_PRICE
    /// </summary>
    public string SellingPriceType { get; set; } = null!;

    /// <summary>
    /// Auto populate from Tax ID
    /// </summary>
    public decimal TaxRatePercentage { get; set; }

    /// <summary>
    /// Auto populate from Primary Supplier Contract tax
    /// </summary>
    public decimal UnitCostExclTax { get; set; }

    /// <summary>
    /// Auto populate from Primary Supplier Contract tax
    /// </summary>
    public int? UnitCostExclTaxId { get; set; }

    /// <summary>
    /// Formula:
    /// Gross Margin = ((Price Inc. Tax – Unit Cost Excl. Tax) / Price Inc. Tax) * 100
    /// </summary>
    public decimal GrossMargin2dp { get; set; }

    /// <summary>
    /// Formula: Net Margin = ((Price Exc. Tax – Unit Cost Excl. Tax) / Price Exc. Tax) * 100
    /// </summary>
    public decimal NetMargin2dp { get; set; }

    /// <summary>
    /// Formula: Price Exc. Tax = (Price Inc. Tax – (Price Inc. Tax * Retail Tax Rate))
    /// </summary>
    public decimal PriceExcTax2dp { get; set; }

    /// <summary>
    /// Auto populate from Primary Supplier Contract tax
    /// </summary>
    public decimal UnitCostExclTax2dp { get; set; }

    public int StoreId { get; set; }

    public bool IsPrimary { get; set; }

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ICollection<ItemMaster> ItemMasterDeliveryMartPrices { get; set; } = new List<ItemMaster>();

    public virtual ICollection<ItemMaster> ItemMasterOutletPrices { get; set; } = new List<ItemMaster>();

    public virtual ICollection<ItemMaster> ItemMasterWholesalePrices { get; set; } = new List<ItemMaster>();

    public virtual ICollection<ItemStoreMap> ItemStoreMapItemSellingDeliveryMartPrimaries { get; set; } = new List<ItemStoreMap>();

    public virtual ICollection<ItemStoreMap> ItemStoreMapItemSellingPricePrimaries { get; set; } = new List<ItemStoreMap>();

    public virtual ICollection<ItemStoreMap> ItemStoreMapItemSellingWholesalePrimaries { get; set; } = new List<ItemStoreMap>();

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual TaxMaster TaxRate { get; set; } = null!;

    public virtual TaxMaster? UnitCostExclTaxNavigation { get; set; }
}
