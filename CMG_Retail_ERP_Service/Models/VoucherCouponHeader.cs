using System;
using System.Collections.Generic;
using CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill.Dto;
using CMG_Retail_ERP_Service.Repositories.Voucher.Dto;

namespace CMG_Retail_ERP_Service.Models;

public partial class VoucherCouponHeader
{
    public int Id { get; set; }

    public string VoucherName { get; set; } = null!;

    /// <summary>
    /// &apos;Discount percentage&apos; or &apos;amount&apos;.
    /// </summary>
    public string VoucherMethod { get; set; } = null!;

    /// <summary>
    /// Voucher discount value.
    /// </summary>
    public decimal VoucherValue { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    /// <summary>
    /// &apos;Active&apos; or &apos;Inactive&apos;.
    /// </summary>
    public string Status { get; set; } = null!;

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
    /// Voucher, Coupon
    /// </summary>
    public string? VoucherType { get; set; }

    public List<VoucherDetailReadDto>? VoucherDetails { get; set; }

    public List<VoucherStoreMapReadDto>? VoucherCouponStoreMaps { get; set; }

}
