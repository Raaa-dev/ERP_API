using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CMG_Retail_ERP_Service.Models;

public partial class RetailErpContext : DbContext
{
    public RetailErpContext(DbContextOptions<RetailErpContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ApprovalLog> ApprovalLogs { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<BrandMaster> BrandMasters { get; set; }

    public virtual DbSet<CloseShiftDetail> CloseShiftDetails { get; set; }

    public virtual DbSet<CloseShiftSummary> CloseShiftSummaries { get; set; }

    public virtual DbSet<CompanyMaster> CompanyMasters { get; set; }

    public virtual DbSet<ConsignmentMarginMaster> ConsignmentMarginMasters { get; set; }

    public virtual DbSet<ConsignmentPurchaseDetail> ConsignmentPurchaseDetails { get; set; }

    public virtual DbSet<ConsignmentPurchaseHeader> ConsignmentPurchaseHeaders { get; set; }

    public virtual DbSet<ConsignmentPurchaseLogDetail> ConsignmentPurchaseLogDetails { get; set; }

    public virtual DbSet<ConsignmentPurchaseLogMaster> ConsignmentPurchaseLogMasters { get; set; }

    public virtual DbSet<ContractCodeSequence> ContractCodeSequences { get; set; }

    public virtual DbSet<CostChangeDetail> CostChangeDetails { get; set; }

    public virtual DbSet<CostChangeHeader> CostChangeHeaders { get; set; }

    public virtual DbSet<CostChangeStoreMap> CostChangeStoreMaps { get; set; }

    public virtual DbSet<CountryMaster> CountryMasters { get; set; }

    public virtual DbSet<CouponDetail> CouponDetails { get; set; }

    public virtual DbSet<CouponHeader> CouponHeaders { get; set; }

    public virtual DbSet<CouponStoreMap> CouponStoreMaps { get; set; }

    public virtual DbSet<CreditNoteMatchingHeader> CreditNoteMatchingHeaders { get; set; }

    public virtual DbSet<CreditTermMaster> CreditTermMasters { get; set; }

    public virtual DbSet<CurrencyMaster> CurrencyMasters { get; set; }

    public virtual DbSet<CustomerMaster> CustomerMasters { get; set; }

    public virtual DbSet<CustomerSpecialPriceDetail> CustomerSpecialPriceDetails { get; set; }

    public virtual DbSet<CustomerSpecialPriceHeader> CustomerSpecialPriceHeaders { get; set; }

    public virtual DbSet<CustomerSpecialPriceImportLog> CustomerSpecialPriceImportLogs { get; set; }

    public virtual DbSet<CustomerSpecialPriceImportLogDetail> CustomerSpecialPriceImportLogDetails { get; set; }

    public virtual DbSet<DeliveryLocationMaster> DeliveryLocationMasters { get; set; }

    public virtual DbSet<DeliveryOrderDetail> DeliveryOrderDetails { get; set; }

    public virtual DbSet<DeliveryOrderHeader> DeliveryOrderHeaders { get; set; }

    public virtual DbSet<DeviceToken> DeviceTokens { get; set; }

    public virtual DbSet<DisposalDetail> DisposalDetails { get; set; }

    public virtual DbSet<DisposalHeader> DisposalHeaders { get; set; }

    public virtual DbSet<ExchangeRateMaster> ExchangeRateMasters { get; set; }

    public virtual DbSet<FileLocation> FileLocations { get; set; }

    public virtual DbSet<GoodReceivingDetail> GoodReceivingDetails { get; set; }

    public virtual DbSet<GoodReceivingHeader> GoodReceivingHeaders { get; set; }

    public virtual DbSet<GoodsReturnCollectionDetail> GoodsReturnCollectionDetails { get; set; }

    public virtual DbSet<GoodsReturnCollectionHeader> GoodsReturnCollectionHeaders { get; set; }

    public virtual DbSet<GoodsReturnDetail> GoodsReturnDetails { get; set; }

    public virtual DbSet<GoodsReturnHeader> GoodsReturnHeaders { get; set; }

    public virtual DbSet<ImplodeExplodeDetail> ImplodeExplodeDetails { get; set; }

    public virtual DbSet<ImplodeExplodeHeader> ImplodeExplodeHeaders { get; set; }

    public virtual DbSet<ImportLog> ImportLogs { get; set; }

    public virtual DbSet<InventoryAdjustmentDetail> InventoryAdjustmentDetails { get; set; }

    public virtual DbSet<InventoryAdjustmentHeader> InventoryAdjustmentHeaders { get; set; }

    public virtual DbSet<InventoryAvgCost> InventoryAvgCosts { get; set; }

    public virtual DbSet<InventoryBatch> InventoryBatches { get; set; }

    public virtual DbSet<InventoryStockBalance> InventoryStockBalances { get; set; }

    public virtual DbSet<InventoryTransaction> InventoryTransactions { get; set; }

    public virtual DbSet<InvoiceFormIdSequence> InvoiceFormIdSequences { get; set; }

    public virtual DbSet<InvoiceFormMaster> InvoiceFormMasters { get; set; }

    public virtual DbSet<InvoiceMatchingHeader> InvoiceMatchingHeaders { get; set; }

    public virtual DbSet<InvoiceMatchingInvoice> InvoiceMatchingInvoices { get; set; }

    public virtual DbSet<InvoiceMatchingProformaInvoice> InvoiceMatchingProformaInvoices { get; set; }

    public virtual DbSet<ItemBarcodeMap> ItemBarcodeMaps { get; set; }

    public virtual DbSet<ItemCategory> ItemCategories { get; set; }

    public virtual DbSet<ItemComponentMap> ItemComponentMaps { get; set; }

    public virtual DbSet<ItemCostLedger> ItemCostLedgers { get; set; }

    public virtual DbSet<ItemDepartment> ItemDepartments { get; set; }

    public virtual DbSet<ItemDivision> ItemDivisions { get; set; }

    public virtual DbSet<ItemGroupDetail> ItemGroupDetails { get; set; }

    public virtual DbSet<ItemGroupHeader> ItemGroupHeaders { get; set; }

    public virtual DbSet<ItemImage> ItemImages { get; set; }

    public virtual DbSet<ItemMaster> ItemMasters { get; set; }

    public virtual DbSet<ItemReturnPolicy> ItemReturnPolicies { get; set; }

    public virtual DbSet<ItemSegment> ItemSegments { get; set; }

    public virtual DbSet<ItemSellingPriceMap> ItemSellingPriceMaps { get; set; }

    public virtual DbSet<ItemStoreMap> ItemStoreMaps { get; set; }

    public virtual DbSet<ItemSubCategory> ItemSubCategories { get; set; }

    public virtual DbSet<ItemSupplierMap> ItemSupplierMaps { get; set; }

    public virtual DbSet<LandingCostAllocationDetail> LandingCostAllocationDetails { get; set; }

    public virtual DbSet<LandingCostAllocationHeader> LandingCostAllocationHeaders { get; set; }

    public virtual DbSet<LandingCostFactor> LandingCostFactors { get; set; }

    public virtual DbSet<MembershipAccount> MembershipAccounts { get; set; }

    public virtual DbSet<MembershipMaster> MembershipMasters { get; set; }

    public virtual DbSet<MembershipTier> MembershipTiers { get; set; }

    public virtual DbSet<MembershipTierItemMap> MembershipTierItemMaps { get; set; }

    public virtual DbSet<MixMatchBillDetail> MixMatchBillDetails { get; set; }

    public virtual DbSet<MixMatchBillHeader> MixMatchBillHeaders { get; set; }

    public virtual DbSet<MixMatchBillStoreMap> MixMatchBillStoreMaps { get; set; }

    public virtual DbSet<MixMatchDetail> MixMatchDetails { get; set; }

    public virtual DbSet<MixMatchHeader> MixMatchHeaders { get; set; }

    public virtual DbSet<MixMatchStoreMap> MixMatchStoreMaps { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<PaymentMethodMaster> PaymentMethodMasters { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<PermissionGroup> PermissionGroups { get; set; }

    public virtual DbSet<PrefixPart> PrefixParts { get; set; }

    public virtual DbSet<PriceChangeDetail> PriceChangeDetails { get; set; }

    public virtual DbSet<PriceChangeHeader> PriceChangeHeaders { get; set; }

    public virtual DbSet<PriceChangeStoreMap> PriceChangeStoreMaps { get; set; }

    public virtual DbSet<PromotionGroup> PromotionGroups { get; set; }

    public virtual DbSet<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }

    public virtual DbSet<PurchaseOrderHeader> PurchaseOrderHeaders { get; set; }

    public virtual DbSet<PurchaseRequestDetail> PurchaseRequestDetails { get; set; }

    public virtual DbSet<PurchaseRequestHeader> PurchaseRequestHeaders { get; set; }

    public virtual DbSet<ReasonCodeMaster> ReasonCodeMasters { get; set; }

    public virtual DbSet<RebateCodeMaster> RebateCodeMasters { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SaleOrderDetail> SaleOrderDetails { get; set; }

    public virtual DbSet<SaleOrderInvoiceDetail> SaleOrderInvoiceDetails { get; set; }

    public virtual DbSet<SaleOrderInvoiceHeader> SaleOrderInvoiceHeaders { get; set; }

    public virtual DbSet<SalesOrderHeader> SalesOrderHeaders { get; set; }

    public virtual DbSet<SalesReceiptDetail> SalesReceiptDetails { get; set; }

    public virtual DbSet<SalesReceiptHeader> SalesReceiptHeaders { get; set; }

    public virtual DbSet<SalesReceiptPayment> SalesReceiptPayments { get; set; }

    public virtual DbSet<SequenceMaster> SequenceMasters { get; set; }

    public virtual DbSet<SoInvoiceCreditNoteDetail> SoInvoiceCreditNoteDetails { get; set; }

    public virtual DbSet<SoInvoiceCreditNoteHeader> SoInvoiceCreditNoteHeaders { get; set; }

    public virtual DbSet<SoInvoiceDebitNoteDetail> SoInvoiceDebitNoteDetails { get; set; }

    public virtual DbSet<SoInvoiceDebitNoteHeader> SoInvoiceDebitNoteHeaders { get; set; }

    public virtual DbSet<StateProvinceMaster> StateProvinceMasters { get; set; }

    public virtual DbSet<StockTakeAdjustmentAudit> StockTakeAdjustmentAudits { get; set; }

    public virtual DbSet<StockTakeAdjustmentDetail> StockTakeAdjustmentDetails { get; set; }

    public virtual DbSet<StockTakeAdjustmentHeader> StockTakeAdjustmentHeaders { get; set; }

    public virtual DbSet<StockTakePlanDetail> StockTakePlanDetails { get; set; }

    public virtual DbSet<StockTakePlanDivisionMap> StockTakePlanDivisionMaps { get; set; }

    public virtual DbSet<StockTakePlanHeader> StockTakePlanHeaders { get; set; }

    public virtual DbSet<StockTakeSubmissionDetail> StockTakeSubmissionDetails { get; set; }

    public virtual DbSet<StockTakeSubmissionHeader> StockTakeSubmissionHeaders { get; set; }

    public virtual DbSet<StoreGroup> StoreGroups { get; set; }

    public virtual DbSet<StoreMaster> StoreMasters { get; set; }

    public virtual DbSet<SupplierContractMaster> SupplierContractMasters { get; set; }

    public virtual DbSet<SupplierMaster> SupplierMasters { get; set; }

    public virtual DbSet<SupplierRebate> SupplierRebates { get; set; }

    public virtual DbSet<SystemSetting> SystemSettings { get; set; }

    public virtual DbSet<TaxMaster> TaxMasters { get; set; }

    public virtual DbSet<Template> Templates { get; set; }

    public virtual DbSet<TransferDetail> TransferDetails { get; set; }

    public virtual DbSet<TransferHeader> TransferHeaders { get; set; }

    public virtual DbSet<TransferVarianceDetail> TransferVarianceDetails { get; set; }

    public virtual DbSet<TransferVarianceHeader> TransferVarianceHeaders { get; set; }

    public virtual DbSet<TransferVerifyInDetail> TransferVerifyInDetails { get; set; }

    public virtual DbSet<TransferVerifyInHeader> TransferVerifyInHeaders { get; set; }

    public virtual DbSet<Translate> Translates { get; set; }

    public virtual DbSet<UomMaster> UomMasters { get; set; }

    public virtual DbSet<UserDeviceLog> UserDeviceLogs { get; set; }

    public virtual DbSet<UserMaster> UserMasters { get; set; }

    public virtual DbSet<VoucherDetail> VoucherDetails { get; set; }

    public virtual DbSet<VoucherHeader> VoucherHeaders { get; set; }

    public virtual DbSet<VoucherStoreMap> VoucherStoreMaps { get; set; }

    public virtual DbSet<WorkflowInstance> WorkflowInstances { get; set; }

    public virtual DbSet<WorkflowPending> WorkflowPendings { get; set; }

    public virtual DbSet<WorkflowStatusHistory> WorkflowStatusHistories { get; set; }

    public virtual DbSet<WorkflowStep> WorkflowSteps { get; set; }

    public virtual DbSet<WorkflowStepRole> WorkflowStepRoles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApprovalLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("approval_log_pk");

            entity.ToTable("approval_log");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Comments)
                .HasMaxLength(300)
                .HasColumnName("comments");
            entity.Property(e => e.DocumentId)
                .HasComment("pr_id, po_id, disposal_id, inventory_adjustment_id")
                .HasColumnName("document_id");
            entity.Property(e => e.DocumentType)
                .HasMaxLength(50)
                .HasComment("'PR', 'PO', 'DISPOSAL', 'INV_ADJ', 'GRN', 'SO'")
                .HasColumnName("document_type");
            entity.Property(e => e.NewStatus)
                .HasMaxLength(50)
                .HasComment("The resulting status of the document after the action (e.g., 'Submitted' , 'Approved' , 'Rejected' , 'Released' ).")
                .HasColumnName("new_status");
            entity.Property(e => e.OldStatus)
                .HasMaxLength(50)
                .HasComment("The status of the document before the action (e.g., 'Drafted' ).")
                .HasColumnName("old_status");
            entity.Property(e => e.PerformedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("performed_at");
            entity.Property(e => e.PerformedByUserId).HasColumnName("performed_by_user_id");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AuditLogs_pkey");

            entity.ToTable("audit_logs");

            entity.HasIndex(e => e.RecordId, "audit_logs_recordid_idx");

            entity.HasIndex(e => e.UserId, "audit_logs_userid_idx");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('\"AuditLogs_Id_seq\"'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.Action).HasColumnName("action");
            entity.Property(e => e.GroupId).HasColumnName("group_id");
            entity.Property(e => e.NewValues)
                .HasColumnType("jsonb")
                .HasColumnName("new_values");
            entity.Property(e => e.OldValues)
                .HasColumnType("jsonb")
                .HasColumnName("old_values");
            entity.Property(e => e.RecordId).HasColumnName("record_id");
            entity.Property(e => e.TableName).HasColumnName("table_name");
            entity.Property(e => e.Timestamp)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("timestamp");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("audit_logs_user_master_fk");
        });

        modelBuilder.Entity<BrandMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("brands_pk");

            entity.ToTable("brand_master");

            entity.HasIndex(e => e.BrandCode, "brand_master_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('brands_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.BrandCode)
                .HasMaxLength(10)
                .HasColumnName("brand_code");
            entity.Property(e => e.BrandDescription)
                .HasMaxLength(150)
                .HasColumnName("brand_description");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Country).WithMany(p => p.BrandMasters)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_brands_country_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.BrandMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("brand_master_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.BrandMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("brand_master_user_master_fk_1");
        });

        modelBuilder.Entity<CloseShiftDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pos_shift_payment_detail_pk");

            entity.ToTable("close_shift_detail");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('pos_shift_payment_detail_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.ActualAmount)
                .HasPrecision(12, 4)
                .HasDefaultValueSql("0")
                .HasColumnName("actual_amount");
            entity.Property(e => e.Description)
                .HasMaxLength(100)
                .HasComment("Cash (KHR), Cash (USD), Credit Card")
                .HasColumnName("description");
            entity.Property(e => e.SaleAmount)
                .HasPrecision(12, 4)
                .HasDefaultValueSql("0")
                .HasColumnName("sale_amount");
            entity.Property(e => e.ShiftId)
                .HasMaxLength(50)
                .HasColumnName("shift_id");
            entity.Property(e => e.ShortageAmount)
                .HasPrecision(12, 4)
                .HasDefaultValueSql("0")
                .HasColumnName("shortage_amount");
            entity.Property(e => e.Tender)
                .HasMaxLength(20)
                .HasComment("KHR, USD, CQR")
                .HasColumnName("tender");
        });

        modelBuilder.Entity<CloseShiftSummary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pos_sales_shift_summary_pk");

            entity.ToTable("close_shift_summary");

            entity.HasIndex(e => e.ShiftId, "pos_sales_shift_summary_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('pos_sales_shift_summary_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.ClosedByCashier)
                .HasMaxLength(50)
                .HasComment("Cashier/User ID from the POS who closed the shift.")
                .HasColumnName("closed_by_cashier");
            entity.Property(e => e.ClosedDatePos)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("closed_date_pos");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.EndDateTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("end_date_time");
            entity.Property(e => e.PosNumber)
                .HasMaxLength(10)
                .HasColumnName("pos_number");
            entity.Property(e => e.Shift)
                .HasMaxLength(30)
                .HasComment("morning, afternoon and evening")
                .HasColumnName("shift");
            entity.Property(e => e.ShiftId)
                .HasMaxLength(50)
                .HasComment("The Shift ID or other unique identifier from the POS system (e.g., from POS dbo.Shift).")
                .HasColumnName("shift_id");
            entity.Property(e => e.StartDateTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("start_date_time");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasComment("Open, Pending, Closed")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.TotalActualAmount)
                .HasPrecision(12, 4)
                .HasComment("To be input the actual tender amount received by the cashier from the customer. (Show by tender list record from POS)")
                .HasColumnName("total_actual_amount");
            entity.Property(e => e.TotalSaleAmount)
                .HasPrecision(12, 4)
                .HasComment("Transaction amount based on item sales.")
                .HasColumnName("total_sale_amount");
            entity.Property(e => e.TotalShortageAmount)
                .HasPrecision(12, 4)
                .HasComment("Displays the shortage or excess amount if the actual amount is higher or lower than the sales amount by tender.")
                .HasColumnName("total_shortage_amount");
            entity.Property(e => e.TransactionDateTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("transaction_date_time");
        });

        modelBuilder.Entity<CompanyMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("companies_pk");

            entity.ToTable("company_master");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('companies_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CompanyAddressEn).HasColumnName("company_address_en");
            entity.Property(e => e.CompanyAddressKh).HasColumnName("company_address_kh");
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(10)
                .HasComment("Allow only 4 digits")
                .HasColumnName("company_code");
            entity.Property(e => e.CompanyNameEn)
                .HasMaxLength(150)
                .HasColumnName("company_name_en");
            entity.Property(e => e.CompanyNameKh)
                .HasMaxLength(150)
                .HasColumnName("company_name_kh");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CurrencyId).HasColumnName("currency_id");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.FinanceSystemCode)
                .HasMaxLength(10)
                .HasColumnName("finance_system_code");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsDefault)
                .HasDefaultValue(false)
                .HasColumnName("is_default");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .HasColumnName("phone_number");
            entity.Property(e => e.StateProvinceId).HasColumnName("state_province_id");
            entity.Property(e => e.TaxCostId)
                .HasComment("Tax Master.")
                .HasColumnName("tax_cost_id");
            entity.Property(e => e.TaxRegistrationNo)
                .HasMaxLength(50)
                .HasColumnName("tax_registration_no");
            entity.Property(e => e.TaxRetailId)
                .HasComment("Tax Master.")
                .HasColumnName("tax_retail_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Country).WithMany(p => p.CompanyMasters)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("company_master_country_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.CompanyMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("company_master_created_user_master_fk");

            entity.HasOne(d => d.Currency).WithMany(p => p.CompanyMasters)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("companies_currencies_fk");

            entity.HasOne(d => d.StateProvince).WithMany(p => p.CompanyMasters)
                .HasForeignKey(d => d.StateProvinceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("company_master_state_province_master_fk");

            entity.HasOne(d => d.TaxCost).WithMany(p => p.CompanyMasterTaxCosts)
                .HasForeignKey(d => d.TaxCostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("company_master_tax_code_cost_master_fk");

            entity.HasOne(d => d.TaxRetail).WithMany(p => p.CompanyMasterTaxRetails)
                .HasForeignKey(d => d.TaxRetailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("company_master_tax_code_retail_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.CompanyMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("company_master_updated_user_master_fk_1");
        });

        modelBuilder.Entity<ConsignmentMarginMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("consignment_margin_master_pk");

            entity.ToTable("consignment_margin_master");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.EndDate)
                .HasComment("When the margin rate expires.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("end_date");
            entity.Property(e => e.ItemHierarchyCode)
                .HasMaxLength(20)
                .HasComment("Optional: If the margin applies only to a specific subcategory/segment of items.")
                .HasColumnName("item_hierarchy_code");
            entity.Property(e => e.MarginPercentage)
                .HasPrecision(5, 2)
                .HasColumnName("margin_percentage");
            entity.Property(e => e.StartDate)
                .HasComment("When the margin rate becomes effective.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("start_date");
            entity.Property(e => e.SupplierContractId).HasColumnName("supplier_contract_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.SupplierContract).WithMany(p => p.ConsignmentMarginMasters)
                .HasForeignKey(d => d.SupplierContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("consignment_margin_master_supplier_contract_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.ConsignmentMarginMasters)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("consignment_margin_master_supplier_master_fk");
        });

        modelBuilder.Entity<ConsignmentPurchaseDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("consignment_sale_transaction_pk");

            entity.ToTable("consignment_purchase_detail");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('consignment_sale_transaction_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.ConsignmentId).HasColumnName("consignment_id");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.MarginPercentage)
                .HasPrecision(5, 2)
                .HasColumnName("margin_percentage");
            entity.Property(e => e.PricePerUnit)
                .HasPrecision(18, 2)
                .HasColumnName("price_per_unit");
            entity.Property(e => e.SaleAmountExcTax).HasColumnName("sale_amount_exc_tax");
            entity.Property(e => e.SaleAmountIncTax).HasColumnName("sale_amount_inc_tax");
            entity.Property(e => e.SaleDateFrom)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("sale_date_from");
            entity.Property(e => e.SaleDateTo)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("sale_date_to");
            entity.Property(e => e.SaleReceiptDetailId).HasColumnName("sale_receipt_detail_id");
            entity.Property(e => e.SalesQty)
                .HasPrecision(12, 2)
                .HasColumnName("sales_qty");
            entity.Property(e => e.TaxAmount).HasColumnName("tax_amount");
            entity.Property(e => e.TaxCode)
                .HasMaxLength(15)
                .HasColumnName("tax_code");
            entity.Property(e => e.TaxPercentage).HasColumnName("tax_percentage");
            entity.Property(e => e.TotalAmountToBePay)
                .HasPrecision(18, 2)
                .HasColumnName("total_amount_to_be_pay");
            entity.Property(e => e.TotalCommission)
                .HasPrecision(18, 2)
                .HasColumnName("total_commission");
            entity.Property(e => e.TotalNetSales)
                .HasPrecision(18, 2)
                .HasColumnName("total_net_sales");

            entity.HasOne(d => d.Consignment).WithMany(p => p.ConsignmentPurchaseDetails)
                .HasForeignKey(d => d.ConsignmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("consignment_purchase_detail_consignment_purchase_eom_fk");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.ConsignmentPurchaseDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("consignment_sale_transaction_item_store_master_fk");
        });

        modelBuilder.Entity<ConsignmentPurchaseHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("consignment_purchase_eom_pk");

            entity.ToTable("consignment_purchase_header");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('consignment_purchase_eom_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.CreatedDate).HasColumnName("created_date");
            entity.Property(e => e.EomPeriod)
                .HasMaxLength(6)
                .HasComment("Month and Year for the consolidation (e.g., '202509').")
                .HasColumnName("eom_period");
            entity.Property(e => e.SaleDateFrom).HasColumnName("sale_date_from");
            entity.Property(e => e.SaleDateTo).HasColumnName("sale_date_to");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasComment("PENDING, UPDATED")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.SupplierContractId).HasColumnName("supplier_contract_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.TaxAmount)
                .HasPrecision(12, 2)
                .HasColumnName("tax_amount");
            entity.Property(e => e.TotalAmountToBePay)
                .HasPrecision(12, 2)
                .HasColumnName("total_amount_to_be_pay");
            entity.Property(e => e.TotalCommission)
                .HasPrecision(12, 2)
                .HasColumnName("total_commission");
            entity.Property(e => e.TotalNetSales)
                .HasPrecision(12, 2)
                .HasColumnName("total_net_sales");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate).HasColumnName("updated_date");

            entity.HasOne(d => d.Company).WithMany(p => p.ConsignmentPurchaseHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("consignment_purchase_header_company_master_fk");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ConsignmentPurchaseHeaderCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("consignment_purchase_header_user_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.ConsignmentPurchaseHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("consignment_purchase_header_store_master_fk");

            entity.HasOne(d => d.SupplierContract).WithMany(p => p.ConsignmentPurchaseHeaders)
                .HasForeignKey(d => d.SupplierContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("consignment_purchase_eom_supplier_contract_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.ConsignmentPurchaseHeaders)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("consignment_purchase_eom_supplier_master_fk");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.ConsignmentPurchaseHeaderUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("consignment_purchase_header_user_updated_master_fk");
        });

        modelBuilder.Entity<ConsignmentPurchaseLogDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("consignment_purchase_log_detail_pkey");

            entity.ToTable("consignment_purchase_log_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.ItemCode)
                .HasMaxLength(50)
                .HasColumnName("item_code");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.LogMasterId).HasColumnName("log_master_id");
            entity.Property(e => e.LogType)
                .HasMaxLength(20)
                .HasColumnName("log_type");
            entity.Property(e => e.Message).HasColumnName("message");

            entity.HasOne(d => d.LogMaster).WithMany(p => p.ConsignmentPurchaseLogDetails)
                .HasForeignKey(d => d.LogMasterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("consignment_purchase_log_detail_log_master_id_fkey");
        });

        modelBuilder.Entity<ConsignmentPurchaseLogMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("consignment_purchase_log_master_pkey");

            entity.ToTable("consignment_purchase_log_master");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.EomPeriod)
                .HasMaxLength(6)
                .HasColumnName("eom_period");
            entity.Property(e => e.ProcessId).HasColumnName("process_id");
            entity.Property(e => e.SaleDateFrom).HasColumnName("sale_date_from");
            entity.Property(e => e.SaleDateTo).HasColumnName("sale_date_to");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.TotalErrors)
                .HasDefaultValue(0)
                .HasColumnName("total_errors");
            entity.Property(e => e.TotalWarnings)
                .HasDefaultValue(0)
                .HasColumnName("total_warnings");
        });

        modelBuilder.Entity<ContractCodeSequence>(entity =>
        {
            entity.HasKey(e => new { e.SupplierId, e.ContractType }).HasName("contract_code_sequence_pkey");

            entity.ToTable("contract_code_sequence");

            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.ContractType)
                .HasMaxLength(50)
                .HasColumnName("contract_type");
            entity.Property(e => e.LastSeq)
                .HasDefaultValue(0)
                .HasColumnName("last_seq");
        });

        modelBuilder.Entity<CostChangeDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("cost_change_detail_pk");

            entity.ToTable("cost_change_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CostChangeId).HasColumnName("cost_change_id");
            entity.Property(e => e.CurrentCost)
                .HasPrecision(12, 2)
                .HasComment("System displaying current effective item unit cost")
                .HasColumnName("current_cost");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.NewCost)
                .HasPrecision(12, 2)
                .HasComment("Allow user to input new item unit cost")
                .HasColumnName("new_cost");

            entity.HasOne(d => d.CostChange).WithMany(p => p.CostChangeDetails)
                .HasForeignKey(d => d.CostChangeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("cost_change_detail_cost_change_header_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.CostChangeDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("cost_change_detail_item_master_fk");
        });

        modelBuilder.Entity<CostChangeHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("cost_change_header_pk");

            entity.ToTable("cost_change_header");

            entity.HasIndex(e => e.CostChangeName, "cost_change_header_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CostChangeCode)
                .HasMaxLength(15)
                .HasColumnName("cost_change_code");
            entity.Property(e => e.CostChangeName)
                .HasMaxLength(150)
                .HasColumnName("cost_change_name");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.EndDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("end_date");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsSync)
                .HasDefaultValue(false)
                .HasColumnName("is_sync");
            entity.Property(e => e.Priority)
                .HasDefaultValue((short)10)
                .HasComment("System auto-generate priority of the price change, the priority will allow user to change later. System will prioritize the lower priority number to be effective over the larger priority number cost change")
                .HasColumnName("priority");
            entity.Property(e => e.Remarks).HasColumnName("remarks");
            entity.Property(e => e.StartDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasComment("DRAFTED,EFFECTED")
                .HasColumnName("status");
            entity.Property(e => e.SupplierContractId).HasColumnName("supplier_contract_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.TransactionType)
                .HasMaxLength(20)
                .HasComment("PERMANENT, TEMPORARY\r\n•	Permanent: Effective date start from start date\r\n•	Temporary: Effective date start from start date and end on end date")
                .HasColumnName("transaction_type");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.CostChangeHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("cost_change_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.CostChangeHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("cost_change_header_user_master_fk");

            entity.HasOne(d => d.SupplierContract).WithMany(p => p.CostChangeHeaders)
                .HasForeignKey(d => d.SupplierContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("cost_change_header_supplier_contract_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.CostChangeHeaders)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("cost_change_header_supplier_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.CostChangeHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("cost_change_header_user_updated_master_fk");
        });

        modelBuilder.Entity<CostChangeStoreMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("cost_change_stores_pk");

            entity.ToTable("cost_change_store_map");

            entity.HasIndex(e => new { e.CostChangeId, e.StoreId }, "cost_change_store_map_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('cost_change_stores_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CostChangeId).HasColumnName("cost_change_id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");

            entity.HasOne(d => d.CostChange).WithMany(p => p.CostChangeStoreMaps)
                .HasForeignKey(d => d.CostChangeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("cost_change_stores_cost_change_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.CostChangeStoreMaps)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("cost_change_stores_store_master_fk");
        });

        modelBuilder.Entity<CountryMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("countries_pk");

            entity.ToTable("country_master");

            entity.HasIndex(e => e.CountryCode, "country_master_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('countries_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CountryCode)
                .HasMaxLength(2)
                .HasColumnName("country_code");
            entity.Property(e => e.CountryName)
                .HasMaxLength(150)
                .HasColumnName("country_name");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DialingCode)
                .HasMaxLength(20)
                .HasComment("To input the dialing code of the country.")
                .HasColumnName("dialing_code");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.CountryMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("country_master_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.CountryMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("country_master_user_master_fk_1");
        });

        modelBuilder.Entity<CouponDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("coupon_detail_pk");

            entity.ToTable("coupon_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CouponId).HasColumnName("coupon_id");
            entity.Property(e => e.CouponNumber)
                .HasMaxLength(50)
                .HasColumnName("coupon_number");
            entity.Property(e => e.TransactionId)
                .HasMaxLength(100)
                .HasColumnName("transaction_id");
            entity.Property(e => e.UsageStatus)
                .HasMaxLength(50)
                .HasDefaultValueSql("'ISSUED'::character varying")
                .HasComment("ISSUED, USED, 'EXPIRED'     \r\n•	Issued: Coupon is ready to use\r\n•	Used: Coupon has been used")
                .HasColumnName("usage_status");
            entity.Property(e => e.UsedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("used_date");

            entity.HasOne(d => d.Coupon).WithMany(p => p.CouponDetails)
                .HasForeignKey(d => d.CouponId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("coupon_detail_coupon_header_fk");
        });

        modelBuilder.Entity<CouponHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("coupon_header_pk");

            entity.ToTable("coupon_header");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CouponId)
                .HasMaxLength(30)
                .HasColumnName("coupon_id");
            entity.Property(e => e.CouponMethod)
                .HasMaxLength(20)
                .HasComment("DISCOUNT_AMOUNT, DISCOUNT_PERCENTAGE")
                .HasColumnName("coupon_method");
            entity.Property(e => e.CouponName)
                .HasMaxLength(250)
                .HasColumnName("coupon_name");
            entity.Property(e => e.CouponValue)
                .HasPrecision(12, 2)
                .HasColumnName("coupon_value");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.EndDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("end_date");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.StartDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'ISSUED'::character varying")
                .HasComment("ISSUED, USED, 'EXPIRED'")
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.CouponHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("coupon_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.CouponHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("coupon_header_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.CouponHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("coupon_header_user_updated_master_fk");
        });

        modelBuilder.Entity<CouponStoreMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("coupon_store_map_pk");

            entity.ToTable("coupon_store_map");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CouponId).HasColumnName("coupon_id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");

            entity.HasOne(d => d.Coupon).WithMany(p => p.CouponStoreMaps)
                .HasForeignKey(d => d.CouponId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("coupon_store_map_coupon_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.CouponStoreMaps)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("coupon_store_map_store_master_fk");
        });

        modelBuilder.Entity<CreditNoteMatchingHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("credit_note_matching_header_pk");

            entity.ToTable("credit_note_matching_header");

            entity.HasIndex(e => e.DocumentNumber, "credit_note_matching_header_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasPrecision(12, 2)
                .HasComment("Input total amount exclude tax based on supplier document.")
                .HasColumnName("amount");
            entity.Property(e => e.AmountInclTax)
                .HasPrecision(18, 2)
                .HasComputedColumnSql("(amount + tax_amount)", true)
                .HasComment("Auto generated amount_incl_tax = amount + tax_amount")
                .HasColumnName("amount_incl_tax");
            entity.Property(e => e.ApprovedByUserId).HasColumnName("approved_by_user_id");
            entity.Property(e => e.ApprovedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("approved_date");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DocumentDate)
                .HasComment("Date Finance performed CN matching.")
                .HasColumnName("document_date");
            entity.Property(e => e.DocumentNumber)
                .HasMaxLength(150)
                .HasColumnName("document_number");
            entity.Property(e => e.DocumentReceivedDate).HasColumnName("document_received_date");
            entity.Property(e => e.GoodReturnCollectionId).HasColumnName("good_return_collection_id");
            entity.Property(e => e.GoodReturnId).HasColumnName("good_return_id");
            entity.Property(e => e.Remark).HasColumnName("remark");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasComment("'DRAFTED', 'UPDATED'.")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.TaxAmount)
                .HasPrecision(12, 2)
                .HasComment("Input tax amount based on supplier document.")
                .HasColumnName("tax_amount");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.ApprovedByUser).WithMany(p => p.CreditNoteMatchingHeaderApprovedByUsers)
                .HasForeignKey(d => d.ApprovedByUserId)
                .HasConstraintName("credit_note_matching_header_user_approved_master_fk");

            entity.HasOne(d => d.Company).WithMany(p => p.CreditNoteMatchingHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("credit_note_matching_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.CreditNoteMatchingHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("credit_note_matching_header_user_master_fk");

            entity.HasOne(d => d.GoodReturnCollection).WithMany(p => p.CreditNoteMatchingHeaders)
                .HasForeignKey(d => d.GoodReturnCollectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("credit_note_matching_header_goods_return_collection_header_fk");

            entity.HasOne(d => d.GoodReturn).WithMany(p => p.CreditNoteMatchingHeaders)
                .HasForeignKey(d => d.GoodReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("credit_note_matching_header_goods_return_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.CreditNoteMatchingHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("credit_note_matching_header_store_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.CreditNoteMatchingHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("credit_note_matching_header_user_updated_master_fk");
        });

        modelBuilder.Entity<CreditTermMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("credit_term_master_pk");

            entity.ToTable("credit_term_master");

            entity.HasIndex(e => e.CreditTermCode, "credit_term_master_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BillCycle)
                .HasMaxLength(20)
                .HasComment("INVOICE, IMMEDIATELY, WEEKLY, MONTHLY, CONSIGNMENT")
                .HasColumnName("bill_cycle");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CreditDays).HasColumnName("credit_days");
            entity.Property(e => e.CreditTermCode)
                .HasMaxLength(10)
                .HasColumnName("credit_term_code");
            entity.Property(e => e.CreditTermDescription)
                .HasMaxLength(150)
                .HasColumnName("credit_term_description");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");
        });

        modelBuilder.Entity<CurrencyMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("currencies_pk");

            entity.ToTable("currency_master");

            entity.HasIndex(e => e.CurrencyCode, "currency_master_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('currencies_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(20)
                .HasColumnName("currency_code");
            entity.Property(e => e.CurrencyDescription)
                .HasMaxLength(150)
                .HasColumnName("currency_description");
            entity.Property(e => e.CurrencySymbol)
                .HasMaxLength(10)
                .HasColumnName("currency_symbol");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsBaseCurrency)
                .HasDefaultValue(false)
                .HasColumnName("is_base_currency");
            entity.Property(e => e.IsUsed)
                .HasDefaultValue(false)
                .HasColumnName("is_used");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.CurrencyMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("currency_master_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.CurrencyMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("currency_master_user_master_fk_1");
        });

        modelBuilder.Entity<CustomerMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("customer_master_pk");

            entity.ToTable("customer_master");

            entity.HasIndex(e => e.CustomerCode, "customer_master_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AccountingCustomerId)
                .HasMaxLength(50)
                .HasColumnName("accounting_customer_id");
            entity.Property(e => e.AddressEn).HasColumnName("address_en");
            entity.Property(e => e.AddressKh).HasColumnName("address_kh");
            entity.Property(e => e.ContactNumber)
                .HasMaxLength(50)
                .HasColumnName("contact_number");
            entity.Property(e => e.ContactPerson)
                .HasMaxLength(150)
                .HasColumnName("contact_person");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CreditTermId).HasColumnName("credit_term_id");
            entity.Property(e => e.CurrencyId).HasColumnName("currency_id");
            entity.Property(e => e.CustomerAccountBankNo)
                .HasMaxLength(50)
                .HasColumnName("customer_account_bank_no");
            entity.Property(e => e.CustomerAccountBranchCode)
                .HasMaxLength(50)
                .HasColumnName("customer_account_branch_code");
            entity.Property(e => e.CustomerBankCode)
                .HasMaxLength(50)
                .HasColumnName("customer_bank_code");
            entity.Property(e => e.CustomerBankSwiftCode)
                .HasMaxLength(50)
                .HasColumnName("customer_bank_swift_code");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(20)
                .HasComment("Auto generate by db")
                .HasColumnName("customer_code");
            entity.Property(e => e.CustomerGroup)
                .HasMaxLength(20)
                .HasComment("INTERNAL_CUSTOMER, EXTERNAL_CUSTOMER")
                .HasColumnName("customer_group");
            entity.Property(e => e.CustomerNameEn)
                .HasMaxLength(150)
                .HasColumnName("customer_name_en");
            entity.Property(e => e.CustomerNameKh)
                .HasMaxLength(150)
                .HasColumnName("customer_name_kh");
            entity.Property(e => e.CustomerSource)
                .HasMaxLength(20)
                .HasComment("LOCAL, INDENT")
                .HasColumnName("customer_source");
            entity.Property(e => e.CustomerType)
                .HasMaxLength(20)
                .HasComment("GENERAL_CUSTOMER, SUPPLIER_REBATE")
                .HasColumnName("customer_type");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsTaxCustomer)
                .HasDefaultValue(false)
                .HasColumnName("is_tax_customer");
            entity.Property(e => e.IsTaxExempted)
                .HasDefaultValue(false)
                .HasColumnName("is_tax_exempted");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(50)
                .HasComment("CASH, BANK_TRANSFER, VOUCHER, CREDIT_CARD, SALES_ON_CREDIT, CHEQUE, OTHER")
                .HasColumnName("payment_method");
            entity.Property(e => e.Postcode)
                .HasMaxLength(20)
                .HasColumnName("postcode");
            entity.Property(e => e.StateProvinceId).HasColumnName("state_province_id");
            entity.Property(e => e.SupplierContractId).HasColumnName("supplier_contract_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.TaxExemptionCertificateNo)
                .HasMaxLength(50)
                .HasColumnName("tax_exemption_certificate_no");
            entity.Property(e => e.TaxRegistrationNo)
                .HasMaxLength(50)
                .HasColumnName("tax_registration_no");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Country).WithMany(p => p.CustomerMasters)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("customer_master_country_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.CustomerMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("customer_master_user_master_fk");

            entity.HasOne(d => d.CreditTerm).WithMany(p => p.CustomerMasters)
                .HasForeignKey(d => d.CreditTermId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("customer_master_credit_term_master_fk");

            entity.HasOne(d => d.Currency).WithMany(p => p.CustomerMasters)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("customer_master_currency_master_fk");

            entity.HasOne(d => d.StateProvince).WithMany(p => p.CustomerMasters)
                .HasForeignKey(d => d.StateProvinceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("customer_master_state_province_master_fk");

            entity.HasOne(d => d.SupplierContract).WithMany(p => p.CustomerMasters)
                .HasForeignKey(d => d.SupplierContractId)
                .HasConstraintName("customer_master_supplier_contract_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.CustomerMasters)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("customer_master_supplier_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.CustomerMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("customer_master_user_master_updated_fk");
        });

        modelBuilder.Entity<CustomerSpecialPriceDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("customer_special_price_detail_pk");

            entity.ToTable("customer_special_price_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CurrentPrice)
                .HasPrecision(12, 2)
                .HasColumnName("current_price");
            entity.Property(e => e.CustomerSpecialPriceId).HasColumnName("customer_special_price_id");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.Margin)
                .HasPrecision(12, 4)
                .HasColumnName("margin");
            entity.Property(e => e.NewPrice)
                .HasPrecision(12, 2)
                .HasComment("The specific price for this item (e.g., $14.00).")
                .HasColumnName("new_price");

            entity.HasOne(d => d.CustomerSpecialPrice).WithMany(p => p.CustomerSpecialPriceDetails)
                .HasForeignKey(d => d.CustomerSpecialPriceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("customer_special_price_detail_customer_special_price_header_fk");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.CustomerSpecialPriceDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("customer_special_price_detail_item_store_master_fk");
        });

        modelBuilder.Entity<CustomerSpecialPriceHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("customer_special_price_rule_pk");

            entity.ToTable("customer_special_price_header");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CustomerId)
                .HasComment("Choose the customer to set a Special Price")
                .HasColumnName("customer_id");
            entity.Property(e => e.EffectiveEndDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("effective_end_date");
            entity.Property(e => e.EffectiveStartDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("effective_start_date");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.PriceType)
                .HasMaxLength(20)
                .HasComment("PERMANENT, PROMOTION")
                .HasColumnName("price_type");
            entity.Property(e => e.PriorityRule)
                .HasDefaultValue((short)10)
                .HasComment("Select from 1-10")
                .HasColumnName("priority_rule");
            entity.Property(e => e.RuleDescription)
                .HasMaxLength(300)
                .HasComment("e.g., \"Promotion Customer 100010 - Chipmong Group\"")
                .HasColumnName("rule_description");
            entity.Property(e => e.RuleId)
                .HasMaxLength(15)
                .HasColumnName("rule_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.CustomerSpecialPriceHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("customer_special_price_header_user_master_fk");

            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerSpecialPriceHeaders)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("customer_special_price_header_customer_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.CustomerSpecialPriceHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("customer_special_price_header_user_updated_master_fk");
        });

        modelBuilder.Entity<CustomerSpecialPriceImportLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("customer_special_price_import_logs_pkey");

            entity.ToTable("customer_special_price_import_logs");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FailedCount)
                .HasDefaultValue(0)
                .HasColumnName("failed_count");
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .HasColumnName("file_name");
            entity.Property(e => e.ImportedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("imported_at");
            entity.Property(e => e.ImportedByUserId).HasColumnName("imported_by_user_id");
            entity.Property(e => e.PriceType)
                .HasMaxLength(50)
                .HasColumnName("price_type");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasColumnName("status");
            entity.Property(e => e.SuccessCount)
                .HasDefaultValue(0)
                .HasColumnName("success_count");
            entity.Property(e => e.TotalRows)
                .HasDefaultValue(0)
                .HasColumnName("total_rows");

            entity.HasOne(d => d.ImportedByUser).WithMany(p => p.CustomerSpecialPriceImportLogs)
                .HasForeignKey(d => d.ImportedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_import_log_user");
        });

        modelBuilder.Entity<CustomerSpecialPriceImportLogDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("customer_special_price_import_log_details_pkey");

            entity.ToTable("customer_special_price_import_log_details");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CustomerSpecialPriceDetailId).HasColumnName("customer_special_price_detail_id");
            entity.Property(e => e.ErrorMessage).HasColumnName("error_message");
            entity.Property(e => e.ImportLogId).HasColumnName("import_log_id");
            entity.Property(e => e.ItemCode)
                .HasMaxLength(100)
                .HasColumnName("item_code");
            entity.Property(e => e.NewPrice)
                .HasPrecision(18, 2)
                .HasColumnName("new_price");
            entity.Property(e => e.RowNumber).HasColumnName("row_number");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasColumnName("status");

            entity.HasOne(d => d.CustomerSpecialPriceDetail).WithMany(p => p.CustomerSpecialPriceImportLogDetails)
                .HasForeignKey(d => d.CustomerSpecialPriceDetailId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_import_log_detail_special_price");

            entity.HasOne(d => d.ImportLog).WithMany(p => p.CustomerSpecialPriceImportLogDetails)
                .HasForeignKey(d => d.ImportLogId)
                .HasConstraintName("fk_import_log_detail_log");
        });

        modelBuilder.Entity<DeliveryLocationMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("delivery_location_master_pk");

            entity.ToTable("delivery_location_master");

            entity.HasIndex(e => e.LocationCode, "delivery_location_master_unique").IsUnique();

            entity.HasIndex(e => e.LocationName, "delivery_location_master_unique_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AddressEn)
                .HasMaxLength(350)
                .HasColumnName("address_en");
            entity.Property(e => e.AddressKh)
                .HasMaxLength(350)
                .HasColumnName("address_kh");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LocationCode)
                .HasMaxLength(20)
                .HasColumnName("location_code");
            entity.Property(e => e.LocationName)
                .HasMaxLength(250)
                .HasColumnName("location_name");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");
        });

        modelBuilder.Entity<DeliveryOrderDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("delivery_order_detail_pk");

            entity.ToTable("delivery_order_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchNumber)
                .HasMaxLength(50)
                .HasColumnName("batch_number");
            entity.Property(e => e.DeliveryOrderId)
                .HasComment("Links line item to DO header")
                .HasColumnName("delivery_order_id");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.Qty)
                .HasPrecision(12, 4)
                .HasComment("Actual delivery quantity (editable in 'Pending' status)")
                .HasColumnName("qty");
            entity.Property(e => e.SoDetailId)
                .HasComment("Links back to the original SO line")
                .HasColumnName("so_detail_id");

            entity.HasOne(d => d.DeliveryOrder).WithMany(p => p.DeliveryOrderDetails)
                .HasForeignKey(d => d.DeliveryOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("delivery_order_detail_delivery_order_master_fk");

            entity.HasOne(d => d.SoDetail).WithMany(p => p.DeliveryOrderDetails)
                .HasForeignKey(d => d.SoDetailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("delivery_order_detail_sale_order_detail_fk");
        });

        modelBuilder.Entity<DeliveryOrderHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("delivery_order_master_pk");

            entity.ToTable("delivery_order_header");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('delivery_order_master_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.BillingAddress).HasColumnName("billing_address");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.CustomerReference)
                .HasMaxLength(50)
                .HasColumnName("customer_reference");
            entity.Property(e => e.DeliveryDate).HasColumnName("delivery_date");
            entity.Property(e => e.DeliveryOrderNumber)
                .HasMaxLength(30)
                .HasComment("Format:\r\n\r\n[Prefix “DO” + YYMM + Sequence 6 digits]\r\n\r\nExample: DO-2511-000310")
                .HasColumnName("delivery_order_number");
            entity.Property(e => e.SaleOrderId).HasColumnName("sale_order_id");
            entity.Property(e => e.SaleOrderNumber)
                .HasMaxLength(50)
                .HasColumnName("sale_order_number");
            entity.Property(e => e.SalePersonUserId).HasColumnName("sale_person_user_id");
            entity.Property(e => e.ShippingAddress).HasColumnName("shipping_address");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Pending'::character varying")
                .HasComment("'Pending', 'Delivered'")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.TotalQty)
                .HasPrecision(18, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_qty");
            entity.Property(e => e.TransactionDate).HasColumnName("transaction_date");
            entity.Property(e => e.Transporter)
                .HasMaxLength(50)
                .HasComment("INTERNAL_TRANSPORTER, EXTERNAL_TRANSPORTER")
                .HasColumnName("transporter");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.DeliveryOrderHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("delivery_order_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.DeliveryOrderHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("fk_userby");

            entity.HasOne(d => d.Customer).WithMany(p => p.DeliveryOrderHeaders)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("delivery_order_header_customer_master_fk");

            entity.HasOne(d => d.SaleOrder).WithMany(p => p.DeliveryOrderHeaders)
                .HasForeignKey(d => d.SaleOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("delivery_order_header_sales_order_header_fk");

            entity.HasOne(d => d.SalePersonUser).WithMany(p => p.DeliveryOrderHeaderSalePersonUsers)
                .HasForeignKey(d => d.SalePersonUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("delivery_order_header_user_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.DeliveryOrderHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("delivery_order_header_store_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.DeliveryOrderHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("fk_updateby");
        });

        modelBuilder.Entity<DeviceToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("device_token_pkey");

            entity.ToTable("device_token");

            entity.HasIndex(e => e.FcmToken, "unique_fcm_token").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.FcmToken).HasColumnName("fcm_token");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.DeviceTokens)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("device_token_users_fk");
        });

        modelBuilder.Entity<DisposalDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("disposal_detail_pk");

            entity.ToTable("disposal_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .HasColumnName("batch_no");
            entity.Property(e => e.DisposalId).HasColumnName("disposal_id");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.InventoryBatchId).HasColumnName("inventory_batch_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.Qty)
                .HasPrecision(12, 4)
                .HasColumnName("qty");

            entity.HasOne(d => d.Disposal).WithMany(p => p.DisposalDetails)
                .HasForeignKey(d => d.DisposalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("disposal_detail_disposal_header_fk");

            entity.HasOne(d => d.InventoryBatch).WithMany(p => p.DisposalDetails)
                .HasForeignKey(d => d.InventoryBatchId)
                .HasConstraintName("disposal_detail_inventory_batch_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.DisposalDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("disposal_detail_item_master_fk");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.DisposalDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("disposal_detail_item_store_master_fk");
        });

        modelBuilder.Entity<DisposalHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("disposal_header_pk");

            entity.ToTable("disposal_header");

            entity.HasIndex(e => e.DisposalNumber, "disposal_header_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.DisposalNumber)
                .HasMaxLength(30)
                .HasColumnName("disposal_number");
            entity.Property(e => e.DivisionId).HasColumnName("division_id");
            entity.Property(e => e.ReasonCodeId).HasColumnName("reason_code_id");
            entity.Property(e => e.Remark).HasColumnName("remark");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.SupplierContractId).HasColumnName("supplier_contract_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.DisposalHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("disposal_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.DisposalHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("disposal_header_user_master_fk");

            entity.HasOne(d => d.Division).WithMany(p => p.DisposalHeaders)
                .HasForeignKey(d => d.DivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("disposal_header_item_divisions_fk");

            entity.HasOne(d => d.ReasonCode).WithMany(p => p.DisposalHeaders)
                .HasForeignKey(d => d.ReasonCodeId)
                .HasConstraintName("disposal_header_reason_code_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.DisposalHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("disposal_header_store_master_fk");

            entity.HasOne(d => d.SupplierContract).WithMany(p => p.DisposalHeaders)
                .HasForeignKey(d => d.SupplierContractId)
                .HasConstraintName("disposal_header_supplier_contract_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.DisposalHeaders)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("disposal_header_supplier_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.DisposalHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("disposal_header_user_updated_master_fk");
        });

        modelBuilder.Entity<ExchangeRateMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("exchange_rate_master_pk");

            entity.ToTable("exchange_rate_master");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.EffectiveDate).HasColumnName("effective_date");
            entity.Property(e => e.ExchangeRateValue)
                .HasPrecision(16, 4)
                .HasColumnName("exchange_rate_value");
            entity.Property(e => e.FromCurrencyId).HasColumnName("from_currency_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ToCurrencyId).HasColumnName("to_currency_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.ExchangeRateMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("exchange_rate_master_created_user_master_fk");

            entity.HasOne(d => d.FromCurrency).WithMany(p => p.ExchangeRateMasterFromCurrencies)
                .HasForeignKey(d => d.FromCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("exchange_rate_master_from_currency_master_fk");

            entity.HasOne(d => d.ToCurrency).WithMany(p => p.ExchangeRateMasterToCurrencies)
                .HasForeignKey(d => d.ToCurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("exchange_rate_master_currency_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.ExchangeRateMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("exchange_rate_master_updated_user_master_fk");
        });

        modelBuilder.Entity<FileLocation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("file_locations_pk");

            entity.ToTable("file_locations");

            entity.HasIndex(e => e.RefId, "file_locations_ref_id_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.FileLink).HasColumnName("file_link");
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .HasColumnName("file_name");
            entity.Property(e => e.FilePath).HasColumnName("file_path");
            entity.Property(e => e.FileType)
                .HasMaxLength(50)
                .HasColumnName("file_type");
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .HasDefaultValueSql("'LOCAL'::character varying")
                .HasColumnName("location");
            entity.Property(e => e.RefId).HasColumnName("ref_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.FileLocations)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("file_locations_user_master_fk");
        });

        modelBuilder.Entity<GoodReceivingDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("good_receiving_detail_pk");

            entity.ToTable("good_receiving_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AllocationPercentage)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("Allocation %\r\n [Total Item Cost by Line] ÷ [Total Cost Per Receiving]")
                .HasColumnName("allocation_percentage");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(30)
                .HasColumnName("batch_no");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.FinalItemCost)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("[LCF Allocation Cost] + [NET COST EXCLUDE TAX]")
                .HasColumnName("final_item_cost");
            entity.Property(e => e.FocQty)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("foc_qty");
            entity.Property(e => e.GrId).HasColumnName("gr_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.LcfAllocationCost)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("LCF Allocation Cost\r\n[Total LCF Cost] * [Allocation %]")
                .HasColumnName("lcf_allocation_cost");
            entity.Property(e => e.NetCostExclTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("Net cost calculate without tax and discount")
                .HasColumnName("net_cost_excl_tax");
            entity.Property(e => e.PoFocQty)
                .HasPrecision(12, 2)
                .HasColumnName("po_foc_qty");
            entity.Property(e => e.PoFocRemainingQty)
                .HasPrecision(12, 2)
                .HasColumnName("po_foc_remaining_qty");
            entity.Property(e => e.PoLineId).HasColumnName("po_line_id");
            entity.Property(e => e.PoLineRemainingQty)
                .HasPrecision(12, 2)
                .HasColumnName("po_line_remaining_qty");
            entity.Property(e => e.PoOrderQty)
                .HasPrecision(12, 2)
                .HasColumnName("po_order_qty");
            entity.Property(e => e.PurchaseTaxRateId).HasColumnName("purchase_tax_rate_id");
            entity.Property(e => e.PurchaseTaxRatePercentage)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("purchase_tax_rate_percentage");
            entity.Property(e => e.ReceivingQty)
                .HasPrecision(12, 2)
                .HasColumnName("receiving_qty");
            entity.Property(e => e.TotalCostInclTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_cost_incl_tax");
            entity.Property(e => e.TotalTaxAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_tax_amount");
            entity.Property(e => e.UnitCost)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("unit_cost");

            entity.HasOne(d => d.Gr).WithMany(p => p.GoodReceivingDetails)
                .HasForeignKey(d => d.GrId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("good_receiving_detail_good_receiving_header_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.GoodReceivingDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("good_receiving_detail_item_master_fk");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.GoodReceivingDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("good_receiving_detail_item_store_master_fk");

            entity.HasOne(d => d.PoLine).WithMany(p => p.GoodReceivingDetails)
                .HasForeignKey(d => d.PoLineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("good_receiving_detail_purchase_order_detail_fk");

            entity.HasOne(d => d.PurchaseTaxRate).WithMany(p => p.GoodReceivingDetails)
                .HasForeignKey(d => d.PurchaseTaxRateId)
                .HasConstraintName("good_receiving_detail_tax_master_fk");
        });

        modelBuilder.Entity<GoodReceivingHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("good_receiving_header_pk");

            entity.ToTable("good_receiving_header");

            entity.HasIndex(e => e.GrNumber, "good_receiving_header_unique").IsUnique();

            entity.HasIndex(e => e.DoNumber, "good_receiving_header_unique_do_number").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CompletedMatchingByUserId).HasColumnName("completed_matching_by_user_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DoNumber)
                .HasMaxLength(30)
                .HasColumnName("do_number");
            entity.Property(e => e.GrDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("gr_date");
            entity.Property(e => e.GrNumber)
                .HasMaxLength(30)
                .HasColumnName("gr_number");
            entity.Property(e => e.PoId).HasColumnName("po_id");
            entity.Property(e => e.PurchaseTaxRateId).HasColumnName("purchase_tax_rate_id");
            entity.Property(e => e.PurchaseTaxRatePercentage)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("purchase_tax_rate_percentage");
            entity.Property(e => e.ReceivedByUserId).HasColumnName("received_by_user_id");
            entity.Property(e => e.ReceivingStoreId).HasColumnName("receiving_store_id");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasComment("DRAFTED, SUBMITTED, PENDING_LCF, COMPLETED_RECEIVED, COMPLETED_MATCHING\r\n\r\n- Drafted: Receiver create receiving and save. \r\n- Pending LCF: applicable only on indent receiving. This status happened after indent receiving updated. \r\n- Completed Received: Store supervisor update receiving. \r\n- Completed Matching: Invoice Matching is Updated.")
                .HasColumnName("status");
            entity.Property(e => e.SupplierContractId)
                .HasComment("Auto-populated from Purchase Order")
                .HasColumnName("supplier_contract_id");
            entity.Property(e => e.SupplierId)
                .HasComment("Auto-populated from Purchase Order")
                .HasColumnName("supplier_id");
            entity.Property(e => e.TotalCostExclTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_cost_excl_tax");
            entity.Property(e => e.TotalCostInclTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_cost_incl_tax");
            entity.Property(e => e.TotalFocReceivedQty)
                .HasPrecision(12, 2)
                .HasColumnName("total_foc_received_qty");
            entity.Property(e => e.TotalReceivedQty)
                .HasPrecision(12, 2)
                .HasColumnName("total_received_qty");
            entity.Property(e => e.TotalTaxAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_tax_amount");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.GoodReceivingHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("good_receiving_header_company_master_fk");

            entity.HasOne(d => d.CompletedMatchingByUser).WithMany(p => p.GoodReceivingHeaderCompletedMatchingByUsers)
                .HasForeignKey(d => d.CompletedMatchingByUserId)
                .HasConstraintName("good_receiving_header_user_completed_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.GoodReceivingHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("good_receiving_header_user_master_fk");

            entity.HasOne(d => d.Po).WithMany(p => p.GoodReceivingHeaders)
                .HasForeignKey(d => d.PoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("good_receiving_header_purchase_order_header_fk");

            entity.HasOne(d => d.PurchaseTaxRate).WithMany(p => p.GoodReceivingHeaders)
                .HasForeignKey(d => d.PurchaseTaxRateId)
                .HasConstraintName("good_receiving_header_tax_master_fk");

            entity.HasOne(d => d.ReceivedByUser).WithMany(p => p.GoodReceivingHeaderReceivedByUsers)
                .HasForeignKey(d => d.ReceivedByUserId)
                .HasConstraintName("good_receiving_header_user_received_master_fk");

            entity.HasOne(d => d.ReceivingStore).WithMany(p => p.GoodReceivingHeaders)
                .HasForeignKey(d => d.ReceivingStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("good_receiving_header_store_master_fk");

            entity.HasOne(d => d.SupplierContract).WithMany(p => p.GoodReceivingHeaders)
                .HasForeignKey(d => d.SupplierContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("good_receiving_header_supplier_contract_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.GoodReceivingHeaders)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("good_receiving_header_supplier_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.GoodReceivingHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("good_receiving_header_user_updated_master_fk");
        });

        modelBuilder.Entity<GoodsReturnCollectionDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("goods_return_collection_detail_pk");

            entity.ToTable("goods_return_collection_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("amount");
            entity.Property(e => e.AmountInclTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("amount_incl_tax");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .HasColumnName("batch_no");
            entity.Property(e => e.CollectMethod)
                .HasMaxLength(30)
                .HasComment("COLLECT, EXCHANGE\r\n\r\n        1.	Collect: Supplier agree to collect.\r\n2.	Exchange: Supplier agree to exchange.")
                .HasColumnName("collect_method");
            entity.Property(e => e.CollectQty)
                .HasPrecision(12, 2)
                .HasComment("Only field for collect goods")
                .HasColumnName("collect_qty");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.GrnCollectionId).HasColumnName("grn_collection_id");
            entity.Property(e => e.GrnDetailId).HasColumnName("grn_detail_id");
            entity.Property(e => e.InventoryBatchId).HasColumnName("inventory_batch_id");
            entity.Property(e => e.IsCnCreated)
                .HasDefaultValue(false)
                .HasComment("True if a CN Matching transaction was auto-created (for 'Collect Goods' only).")
                .HasColumnName("is_cn_created");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.TaxAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("tax_amount");
            entity.Property(e => e.UnitCost)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("unit_cost");

            entity.HasOne(d => d.GrnCollection).WithMany(p => p.GoodsReturnCollectionDetails)
                .HasForeignKey(d => d.GrnCollectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_collection_detail_goods_return_collection_header_f");

            entity.HasOne(d => d.GrnDetail).WithMany(p => p.GoodsReturnCollectionDetails)
                .HasForeignKey(d => d.GrnDetailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_collection_detail_goods_return_detail_fk");

            entity.HasOne(d => d.InventoryBatch).WithMany(p => p.GoodsReturnCollectionDetails)
                .HasForeignKey(d => d.InventoryBatchId)
                .HasConstraintName("goods_return_collection_detail_inventory_batch_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.GoodsReturnCollectionDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_collection_detail_item_master_fk");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.GoodsReturnCollectionDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_collection_detail_item_store_master_fk");
        });

        modelBuilder.Entity<GoodsReturnCollectionHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("goods_return_collection_pk");

            entity.ToTable("goods_return_collection_header");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('goods_return_collection_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CollectMethod)
                .HasMaxLength(30)
                .HasComment("COLLECT, EXCHANGE\r\n\r\n        1.	Collect: Supplier agree to collect.\r\n2.	Exchange: Supplier agree to exchange.")
                .HasColumnName("collect_method");
            entity.Property(e => e.CollectedByUserId)
                .HasComment("User who performed the 'Perform Collect' function.")
                .HasColumnName("collected_by_user_id");
            entity.Property(e => e.CollectionDate)
                .HasComment("Date the supplier came to collect (e.g., '2025-11-04').")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("collection_date");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DivisionId).HasColumnName("division_id");
            entity.Property(e => e.GoodReturnId)
                .HasComment("A GRN can only be collected once.")
                .HasColumnName("good_return_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasComment("DRAFTED, UPDATED\r\n\r\n•	Drafted: User created return.\r\n•	Submitted: User submitted return for approve.")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.SupplierContractId).HasColumnName("supplier_contract_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.TaxId).HasColumnName("tax_id");
            entity.Property(e => e.TaxRatePercentage)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("tax_rate_percentage");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_amount");
            entity.Property(e => e.TotalAmtInclTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_amt_incl_tax");
            entity.Property(e => e.TotalTaxAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_tax_amount");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CollectedByUser).WithMany(p => p.GoodsReturnCollectionHeaderCollectedByUsers)
                .HasForeignKey(d => d.CollectedByUserId)
                .HasConstraintName("goods_return_collection_header_user_collected_master_fk");

            entity.HasOne(d => d.Company).WithMany(p => p.GoodsReturnCollectionHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_collection_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.GoodsReturnCollectionHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("goods_return_collection_header_user_master_fk");

            entity.HasOne(d => d.Division).WithMany(p => p.GoodsReturnCollectionHeaders)
                .HasForeignKey(d => d.DivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_collection_header_item_divisions_fk");

            entity.HasOne(d => d.GoodReturn).WithMany(p => p.GoodsReturnCollectionHeaders)
                .HasForeignKey(d => d.GoodReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_collection_header_goods_return_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.GoodsReturnCollectionHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_collection_header_store_master_fk");

            entity.HasOne(d => d.SupplierContract).WithMany(p => p.GoodsReturnCollectionHeaders)
                .HasForeignKey(d => d.SupplierContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_collection_header_supplier_contract_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.GoodsReturnCollectionHeaders)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_collection_header_supplier_master_fk");

            entity.HasOne(d => d.Tax).WithMany(p => p.GoodsReturnCollectionHeaders)
                .HasForeignKey(d => d.TaxId)
                .HasConstraintName("goods_return_collection_header_tax_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.GoodsReturnCollectionHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("goods_return_collection_header_user_updated_master_fk");
        });

        modelBuilder.Entity<GoodsReturnDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("goods_return_detail_pk");

            entity.ToTable("goods_return_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .HasComment("Batch number of the item being returned.")
                .HasColumnName("batch_no");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.GrnId).HasColumnName("grn_id");
            entity.Property(e => e.InventoryBatchId).HasColumnName("inventory_batch_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.Qty)
                .HasPrecision(12, 2)
                .HasColumnName("qty");
            entity.Property(e => e.QtyRemaining)
                .HasPrecision(18, 2)
                .HasComputedColumnSql("(qty - qty_reserved)", true)
                .HasComment("Auto generated qty_remaining = qty - qty_reserved")
                .HasColumnName("qty_remaining");
            entity.Property(e => e.QtyReserved)
                .HasPrecision(12, 2)
                .HasColumnName("qty_reserved");

            entity.HasOne(d => d.Grn).WithMany(p => p.GoodsReturnDetails)
                .HasForeignKey(d => d.GrnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_detail_goods_return_header_fk");

            entity.HasOne(d => d.InventoryBatch).WithMany(p => p.GoodsReturnDetails)
                .HasForeignKey(d => d.InventoryBatchId)
                .HasConstraintName("goods_return_detail_inventory_batch_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.GoodsReturnDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_detail_item_master_fk");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.GoodsReturnDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_detail_item_store_master_fk");
        });

        modelBuilder.Entity<GoodsReturnHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("goods_return_header_pk");

            entity.ToTable("goods_return_header");

            entity.HasIndex(e => e.ReturnNumber, "goods_return_header_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ApprovalDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("approval_date");
            entity.Property(e => e.ApprovedByUserId).HasColumnName("approved_by_user_id");
            entity.Property(e => e.CollectedByUserId).HasColumnName("collected_by_user_id");
            entity.Property(e => e.CollectedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("collected_date");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DivisionId).HasColumnName("division_id");
            entity.Property(e => e.ReasonCodeId).HasColumnName("reason_code_id");
            entity.Property(e => e.ReturnNumber)
                .HasMaxLength(50)
                .HasComment("System-generated unique return number.")
                .HasColumnName("return_number");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasComment("DRAFTED, SUBMITTED, REJECTED, APPROVED, COLLECTED\r\n\r\n•	Drafted: User created return.\r\n•	Submitted: User submitted return for approve.\r\n•	Rejected: User rejected submit transaction.\r\n•	Approved: User rejected submit transaction.\r\n•	Collected: User update collected return.")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.SupplierConfirmNote).HasColumnName("supplier_confirm_note");
            entity.Property(e => e.SupplierContractId).HasColumnName("supplier_contract_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.TotalCollectedQty)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_collected_qty");
            entity.Property(e => e.TotalReturnQty)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_return_qty");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CollectedByUser).WithMany(p => p.GoodsReturnHeaderCollectedByUsers)
                .HasForeignKey(d => d.CollectedByUserId)
                .HasConstraintName("goods_return_header_user_collected_master_fk");

            entity.HasOne(d => d.Company).WithMany(p => p.GoodsReturnHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.GoodsReturnHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("goods_return_header_user_master_fk");

            entity.HasOne(d => d.Division).WithMany(p => p.GoodsReturnHeaders)
                .HasForeignKey(d => d.DivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_header_item_divisions_fk");

            entity.HasOne(d => d.ReasonCode).WithMany(p => p.GoodsReturnHeaders)
                .HasForeignKey(d => d.ReasonCodeId)
                .HasConstraintName("goods_return_header_reason_code_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.GoodsReturnHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_header_store_master_fk");

            entity.HasOne(d => d.SupplierContract).WithMany(p => p.GoodsReturnHeaders)
                .HasForeignKey(d => d.SupplierContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_header_supplier_contract_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.GoodsReturnHeaders)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("goods_return_header_supplier_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.GoodsReturnHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("goods_return_header_user_updated_master_fk");
        });

        modelBuilder.Entity<ImplodeExplodeDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("implode_explode_detail_pk");

            entity.ToTable("implode_explode_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(50)
                .HasColumnName("batch_no");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.GeneralItemStoreId).HasColumnName("general_item_store_id");
            entity.Property(e => e.ImplodeExplodeId).HasColumnName("implode_explode_id");
            entity.Property(e => e.InnerItemId).HasColumnName("inner_item_id");
            entity.Property(e => e.InnerQty)
                .HasPrecision(12, 2)
                .HasComment("Inner qty = Master item qty * BOM Qty")
                .HasColumnName("inner_qty");
            entity.Property(e => e.InventoryBatchId).HasColumnName("inventory_batch_id");
            entity.Property(e => e.MasterQty)
                .HasPrecision(12, 2)
                .HasComment("Master qty = Required Qty in item component map")
                .HasColumnName("master_qty");
            entity.Property(e => e.TotalCost)
                .HasPrecision(12, 4)
                .HasColumnName("total_cost");
            entity.Property(e => e.TotalCost2dp)
                .HasPrecision(12, 2)
                .HasColumnName("total_cost_2dp");
            entity.Property(e => e.UnitCost)
                .HasPrecision(12, 2)
                .HasColumnName("unit_cost");

            entity.HasOne(d => d.GeneralItemStore).WithMany(p => p.ImplodeExplodeDetails)
                .HasForeignKey(d => d.GeneralItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("implode_explode_detail_item_store_map_fk");

            entity.HasOne(d => d.ImplodeExplode).WithMany(p => p.ImplodeExplodeDetails)
                .HasForeignKey(d => d.ImplodeExplodeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("implode_explode_detail_implode_explode_header_fk");

            entity.HasOne(d => d.InnerItem).WithMany(p => p.ImplodeExplodeDetails)
                .HasForeignKey(d => d.InnerItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("implode_explode_detail_item_master_fk");

            entity.HasOne(d => d.InventoryBatch).WithMany(p => p.ImplodeExplodeDetails)
                .HasForeignKey(d => d.InventoryBatchId)
                .HasConstraintName("implode_explode_detail_inventory_batch_fk");
        });

        modelBuilder.Entity<ImplodeExplodeHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("implode_explode_header_pk");

            entity.ToTable("implode_explode_header");

            entity.HasIndex(e => new { e.StoreId, e.BomItemStoreId, e.BomQty }, "implode_explode_header_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(30)
                .HasColumnName("batch_no");
            entity.Property(e => e.BomItemId).HasColumnName("bom_item_id");
            entity.Property(e => e.BomItemStoreId).HasColumnName("bom_item_store_id");
            entity.Property(e => e.BomQty)
                .HasPrecision(12, 2)
                .HasColumnName("bom_qty");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DocumentNumber)
                .HasMaxLength(20)
                .HasComment("Auto populate")
                .HasColumnName("document_number");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.ReasonCodeId).HasColumnName("reason_code_id");
            entity.Property(e => e.Remark).HasColumnName("remark");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasComment("DRAFTED, IMPLODED, EXPLODED")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.BomItem).WithMany(p => p.ImplodeExplodeHeaders)
                .HasForeignKey(d => d.BomItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("implode_explode_header_item_master_fk");

            entity.HasOne(d => d.BomItemStore).WithMany(p => p.ImplodeExplodeHeaders)
                .HasForeignKey(d => d.BomItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("implode_explode_header_item_store_map_fk");

            entity.HasOne(d => d.Company).WithMany(p => p.ImplodeExplodeHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("implode_explode_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.ImplodeExplodeHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("implode_explode_header_user_master_fk");

            entity.HasOne(d => d.ReasonCode).WithMany(p => p.ImplodeExplodeHeaders)
                .HasForeignKey(d => d.ReasonCodeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("implode_explode_header_reason_code_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.ImplodeExplodeHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("implode_explode_header_store_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.ImplodeExplodeHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("implode_explode_header_user_updated_master_fk");
        });

        modelBuilder.Entity<ImportLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("import_plan_logs_pk");

            entity.ToTable("import_logs");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('import_plan_logs_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.ApprovalDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("approval_date");
            entity.Property(e => e.ApproverUserId).HasColumnName("approver_user_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.ErrorFilePath).HasColumnName("error_file_path");
            entity.Property(e => e.ErrorLogs).HasColumnName("error_logs");
            entity.Property(e => e.FileName)
                .HasMaxLength(250)
                .HasColumnName("file_name");
            entity.Property(e => e.FilePath).HasColumnName("file_path");
            entity.Property(e => e.ImportStatus)
                .HasDefaultValue(false)
                .HasColumnName("import_status");
            entity.Property(e => e.ImportType)
                .HasMaxLength(50)
                .HasColumnName("import_type");
            entity.Property(e => e.Message).HasColumnName("message");
            entity.Property(e => e.Reason)
                .HasMaxLength(250)
                .HasColumnName("reason");
            entity.Property(e => e.RejectedByUserId).HasColumnName("rejected_by_user_id");
            entity.Property(e => e.RejectedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("rejected_date");
            entity.Property(e => e.Remark)
                .HasMaxLength(250)
                .HasColumnName("remark");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Pending'::character varying")
                .HasComment("Pending, Approved, Rejected")
                .HasColumnName("status");
            entity.Property(e => e.SuccessFilePath).HasColumnName("success_file_path");
            entity.Property(e => e.TotalRows)
                .HasDefaultValue(0)
                .HasColumnName("total_rows");

            entity.HasOne(d => d.ApproverUser).WithMany(p => p.ImportLogApproverUsers)
                .HasForeignKey(d => d.ApproverUserId)
                .HasConstraintName("import_logs_approver_user_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.ImportLogCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("import_logs_user_master_fk");
        });

        modelBuilder.Entity<InventoryAdjustmentDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("inventory_adjustment_detail_pk");

            entity.ToTable("inventory_adjustment_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchNumber)
                .HasMaxLength(50)
                .HasColumnName("batch_number");
            entity.Property(e => e.CostToAdjust)
                .HasPrecision(12, 2)
                .HasComment("To input cost for adjust. Total cost –/+ cost to adjust.")
                .HasColumnName("cost_to_adjust");
            entity.Property(e => e.CurrentItemCost)
                .HasPrecision(12, 2)
                .HasColumnName("current_item_cost");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.InventoryAdjustmentId).HasColumnName("inventory_adjustment_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.QtyToAdjust)
                .HasPrecision(12, 2)
                .HasComment("To input qty for adjust. Total Qty –/+ Qty to adjust.")
                .HasColumnName("qty_to_adjust");
            entity.Property(e => e.RemainingQty)
                .HasPrecision(12, 2)
                .HasColumnName("remaining_qty");

            entity.HasOne(d => d.InventoryAdjustment).WithMany(p => p.InventoryAdjustmentDetails)
                .HasForeignKey(d => d.InventoryAdjustmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_adjustment_detail_inventory_adjustment_header_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.InventoryAdjustmentDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_adjustment_detail_item_master_fk");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.InventoryAdjustmentDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_adjustment_detail_item_store_master_fk");
        });

        modelBuilder.Entity<InventoryAdjustmentHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("inventory_adjustment_header_pk");

            entity.ToTable("inventory_adjustment_header");

            entity.HasIndex(e => e.AdjustmentNumber, "inventory_adjustment_header_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AdjustmentNumber)
                .HasMaxLength(50)
                .HasColumnName("adjustment_number");
            entity.Property(e => e.AdjustmentType)
                .HasMaxLength(20)
                .HasComment("OUT, IN\r\n\r\n•	Out: To decrease inventory/cost\r\n•	In: To increase inventory/cost")
                .HasColumnName("adjustment_type");
            entity.Property(e => e.ApprovedByUserId).HasColumnName("approved_by_user_id");
            entity.Property(e => e.ApprovedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("approved_date");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DivisionId).HasColumnName("division_id");
            entity.Property(e => e.ReasonCodeId).HasColumnName("reason_code_id");
            entity.Property(e => e.RejectedByUserId).HasColumnName("rejected_by_user_id");
            entity.Property(e => e.RejectedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("rejected_date");
            entity.Property(e => e.Remark).HasColumnName("remark");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasComment("DRAFTED, SUBMITTED, REJECTED, APPROVED")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.SubmittedByUserId).HasColumnName("submitted_by_user_id");
            entity.Property(e => e.SubmittedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("submitted_date");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.ApprovedByUser).WithMany(p => p.InventoryAdjustmentHeaderApprovedByUsers)
                .HasForeignKey(d => d.ApprovedByUserId)
                .HasConstraintName("inventory_adjustment_header_user_approved_master_fk");

            entity.HasOne(d => d.Company).WithMany(p => p.InventoryAdjustmentHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_adjustment_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.InventoryAdjustmentHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("inventory_adjustment_header_user_master_fk");

            entity.HasOne(d => d.Division).WithMany(p => p.InventoryAdjustmentHeaders)
                .HasForeignKey(d => d.DivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_adjustment_header_item_divisions_fk");

            entity.HasOne(d => d.ReasonCode).WithMany(p => p.InventoryAdjustmentHeaders)
                .HasForeignKey(d => d.ReasonCodeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_adjustment_header_reason_code_master_fk");

            entity.HasOne(d => d.RejectedByUser).WithMany(p => p.InventoryAdjustmentHeaderRejectedByUsers)
                .HasForeignKey(d => d.RejectedByUserId)
                .HasConstraintName("inventory_adjustment_header_user_rejected_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.InventoryAdjustmentHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_adjustment_header_store_master_fk");

            entity.HasOne(d => d.SubmittedByUser).WithMany(p => p.InventoryAdjustmentHeaderSubmittedByUsers)
                .HasForeignKey(d => d.SubmittedByUserId)
                .HasConstraintName("inventory_adjustment_header_user_submitted_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.InventoryAdjustmentHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("inventory_adjustment_header_user_updated_master_fk");
        });

        modelBuilder.Entity<InventoryAvgCost>(entity =>
        {
            entity.HasKey(e => new { e.StoreId, e.ItemId }).HasName("inventory_avg_cost_pkey");

            entity.ToTable("inventory_avg_cost");

            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.AvgCost)
                .HasPrecision(18, 4)
                .HasColumnName("avg_cost");
            entity.Property(e => e.AvgCost2dp)
                .HasPrecision(18, 2)
                .HasColumnName("avg_cost_2dp");
            entity.Property(e => e.LastCalculatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("last_calculated_at");
            entity.Property(e => e.TotalQty)
                .HasPrecision(18, 4)
                .HasColumnName("total_qty");
            entity.Property(e => e.TotalValue)
                .HasPrecision(18, 4)
                .HasColumnName("total_value");
            entity.Property(e => e.TotalValue2dp)
                .HasPrecision(18, 2)
                .HasColumnName("total_value_2dp");

            entity.HasOne(d => d.Item).WithMany(p => p.InventoryAvgCosts)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_avg_cost_item_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.InventoryAvgCosts)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_avg_cost_store_master_fk");
        });

        modelBuilder.Entity<InventoryBatch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("inventory_batch_pkey");

            entity.ToTable("inventory_batch");

            entity.HasIndex(e => new { e.ItemId, e.StoreId, e.BatchNo }, "inventory_batch_item_id_store_id_batch_no_key").IsUnique();

            entity.HasIndex(e => e.ReferenceGrId, "inventory_batch_reference_gr_id_idx");

            entity.HasIndex(e => e.ReferenceGrLineId, "inventory_batch_reference_gr_line_id_idx");

            entity.HasIndex(e => e.BatchNo, "inventory_batch_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(100)
                .HasColumnName("batch_no");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ReceivedDate).HasColumnName("received_date");
            entity.Property(e => e.ReferenceGrId).HasColumnName("reference_gr_id");
            entity.Property(e => e.ReferenceGrLineId).HasColumnName("reference_gr_line_id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");

            entity.HasOne(d => d.Item).WithMany(p => p.InventoryBatches)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_batch_item_master_fk");

            entity.HasOne(d => d.ReferenceGr).WithMany(p => p.InventoryBatches)
                .HasForeignKey(d => d.ReferenceGrId)
                .HasConstraintName("inventory_batch_good_receiving_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.InventoryBatches)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_batch_store_master_fk");
        });

        modelBuilder.Entity<InventoryStockBalance>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("inventory_stock_balance");

            entity.HasIndex(e => new { e.ItemId, e.StoreId }, "idx_stock_item_store");

            entity.HasIndex(e => new { e.StoreId, e.ItemId }, "uq_stock_no_batch")
                .IsUnique()
                .HasFilter("(batch_id IS NULL)");

            entity.HasIndex(e => new { e.StoreId, e.ItemId, e.BatchId }, "uq_stock_with_batch")
                .IsUnique()
                .HasFilter("(batch_id IS NOT NULL)");

            entity.Property(e => e.BatchId).HasColumnName("batch_id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.LastUpdated)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("last_updated");
            entity.Property(e => e.QtyAvailable)
                .HasPrecision(18, 2)
                .HasColumnName("qty_available");
            entity.Property(e => e.QtyOnAllocated)
                .HasPrecision(18, 2)
                .HasColumnName("qty_on_allocated");
            entity.Property(e => e.QtyOnHand)
                .HasPrecision(18, 2)
                .HasColumnName("qty_on_hand");
            entity.Property(e => e.QtyOnLcf)
                .HasPrecision(18, 2)
                .HasColumnName("qty_on_lcf");
            entity.Property(e => e.QtyOnOrder)
                .HasPrecision(18, 2)
                .HasColumnName("qty_on_order");
            entity.Property(e => e.QtyReserved)
                .HasPrecision(18, 2)
                .HasColumnName("qty_reserved");
            entity.Property(e => e.StoreId).HasColumnName("store_id");

            entity.HasOne(d => d.Batch).WithMany()
                .HasForeignKey(d => d.BatchId)
                .HasConstraintName("inventory_stock_balance_inventory_batch_fk");

            entity.HasOne(d => d.Company).WithMany()
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_stock_balance_company_master_fk");

            entity.HasOne(d => d.Item).WithMany()
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_stock_balance_item_master_fk");

            entity.HasOne(d => d.Store).WithMany()
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_stock_balance_store_master_fk");
        });

        modelBuilder.Entity<InventoryTransaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("inventory_transaction_pkey");

            entity.ToTable("inventory_transaction");

            entity.HasIndex(e => e.ReferenceId, "inventory_transaction_reference_id_idx");

            entity.HasIndex(e => e.ReferenceLineId, "inventory_transaction_reference_line_id_idx");

            entity.HasIndex(e => new { e.ReferenceType, e.ReferenceId }, "inventory_transaction_reference_type_reference_id_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchId).HasColumnName("batch_id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.DocumentNumber)
                .HasMaxLength(100)
                .HasColumnName("document_number");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.QtyIn)
                .HasPrecision(18, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("qty_in");
            entity.Property(e => e.QtyOut)
                .HasPrecision(18, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("qty_out");
            entity.Property(e => e.ReferenceId).HasColumnName("reference_id");
            entity.Property(e => e.ReferenceLineId).HasColumnName("reference_line_id");
            entity.Property(e => e.ReferenceType)
                .HasMaxLength(50)
                .HasColumnName("reference_type");
            entity.Property(e => e.StockType)
                .HasMaxLength(50)
                .HasComment("QTY_ON_HAND, QTY_ON_ORDER, QTY_ON_ALLOCATED, QTY_ON_LCF, QTY_AVAILABLE")
                .HasColumnName("stock_type");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.TotalCost)
                .HasPrecision(18, 4)
                .HasColumnName("total_cost");
            entity.Property(e => e.TotalCost2dp)
                .HasPrecision(18, 2)
                .HasColumnName("total_cost_2dp");
            entity.Property(e => e.TransactionDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("transaction_date");
            entity.Property(e => e.TransactionType)
                .HasMaxLength(30)
                .HasComment("PURCHASE_ORDER, GOOD_RECEIVED, GOODS_RETURN, SALE, TRANSFER_IN, TRANSFER_OUT, ADJUSTMENT,")
                .HasColumnName("transaction_type");
            entity.Property(e => e.UnitCost)
                .HasPrecision(18, 4)
                .HasColumnName("unit_cost");
            entity.Property(e => e.UnitCost2dp)
                .HasPrecision(18, 2)
                .HasColumnName("unit_cost_2dp");

            entity.HasOne(d => d.Batch).WithMany(p => p.InventoryTransactions)
                .HasForeignKey(d => d.BatchId)
                .HasConstraintName("inventory_transaction_inventory_batch_fk");

            entity.HasOne(d => d.Company).WithMany(p => p.InventoryTransactions)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_transaction_company_master_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.InventoryTransactions)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_transaction_item_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.InventoryTransactions)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_transaction_store_master_fk");
        });

        modelBuilder.Entity<InvoiceFormIdSequence>(entity =>
        {
            entity.HasKey(e => e.StoreId).HasName("invoice_form_id_sequence_pkey");

            entity.ToTable("invoice_form_id_sequence");

            entity.Property(e => e.StoreId)
                .ValueGeneratedNever()
                .HasColumnName("store_id");
            entity.Property(e => e.LastSeq)
                .HasDefaultValue(0)
                .HasColumnName("last_seq");
        });

        modelBuilder.Entity<InvoiceFormMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("invoice_forms_pk");

            entity.ToTable("invoice_form_master");

            entity.HasIndex(e => e.FormId, "invoice_form_master_form_id_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('invoice_forms_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CreditNotePrefix)
                .HasMaxLength(10)
                .HasColumnName("credit_note_prefix");
            entity.Property(e => e.DebitNotePrefix)
                .HasMaxLength(10)
                .HasColumnName("debit_note_prefix");
            entity.Property(e => e.EffectiveDate).HasColumnName("effective_date");
            entity.Property(e => e.FormId)
                .HasMaxLength(20)
                .HasColumnName("form_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.NonTaxableCustomerPrefix)
                .HasMaxLength(10)
                .HasColumnName("non_taxable_customer_prefix");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.TaxableCustomerPrefix)
                .HasMaxLength(10)
                .HasColumnName("taxable_customer_prefix");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.InvoiceFormMasters)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoice_form_master_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.InvoiceFormMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("invoice_form_master_created_user_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.InvoiceFormMasters)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoice_form_master_store_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.InvoiceFormMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("invoice_form_master_updated_user_master_fk");
        });

        modelBuilder.Entity<InvoiceMatchingHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("invoice_matching_header_pk");

            entity.ToTable("invoice_matching_header");

            entity.HasIndex(e => e.MatchNumber, "invoice_matching_header_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AdjustedAmount)
                .HasPrecision(12, 2)
                .HasComputedColumnSql("(pfi_inv_amount_excl_tax - pfi_total_amount_excl_tax)", true)
                .HasComment("GENERATED ALWAYS AS ((pfi_inv_amount_excl_tax - pfi_total_amount_excl_tax))")
                .HasColumnName("adjusted_amount");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreateMethod)
                .HasMaxLength(20)
                .HasComment("AUTO, MANUAL")
                .HasColumnName("create_method");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CreditTermId).HasColumnName("credit_term_id");
            entity.Property(e => e.CurrencyId)
                .HasComment("Auto populate from Supplier Master")
                .HasColumnName("currency_id");
            entity.Property(e => e.InvoiceTotalAmountInclTax)
                .HasPrecision(12, 4)
                .HasDefaultValueSql("0")
                .HasColumnName("invoice_total_amount_incl_tax");
            entity.Property(e => e.InvoiceTotalAmtExclTax)
                .HasPrecision(12, 4)
                .HasDefaultValueSql("0")
                .HasColumnName("invoice_total_amt_excl_tax");
            entity.Property(e => e.InvoiceTotalTaxAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("invoice_total_tax_amount");
            entity.Property(e => e.MatchNumber)
                .HasMaxLength(30)
                .HasColumnName("match_number");
            entity.Property(e => e.MatchedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("matched_date");
            entity.Property(e => e.PfiInvAmountExclTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("pfi_inv_amount_excl_tax");
            entity.Property(e => e.PfiInvAmountInclTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("pfi_inv_amount_incl_tax");
            entity.Property(e => e.PfiInvTaxAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("pfi_inv_tax_amount");
            entity.Property(e => e.PfiTotalAmountExclTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("pfi_total_amount_excl_tax");
            entity.Property(e => e.PfiTotalAmountInclTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("pfi_total_amount_incl_tax");
            entity.Property(e => e.PfiTotalTaxAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("pfi_total_tax_amount");
            entity.Property(e => e.Remark).HasColumnName("remark");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasComment("DRAFTED, PENDING, SUBMITTED, COMPLETED_MATCHING, REJECTED")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.SupplierContractId).HasColumnName("supplier_contract_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.SupplierType)
                .HasMaxLength(20)
                .HasComment("LOCAL, INDENT")
                .HasColumnName("supplier_type");
            entity.Property(e => e.TaxRateId).HasColumnName("tax_rate_id");
            entity.Property(e => e.TaxRatePercentage)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("tax_rate_percentage");
            entity.Property(e => e.TotalToleranceAmount)
                .HasPrecision(12, 2)
                .HasComputedColumnSql("((pfi_inv_amount_excl_tax - pfi_total_amount_excl_tax) / NULLIF(pfi_inv_amount_excl_tax, (0)::numeric))", true)
                .HasColumnName("total_tolerance_amount");
            entity.Property(e => e.TotalVarianceAmount)
                .HasPrecision(12, 2)
                .HasComputedColumnSql("(pfi_inv_amount_excl_tax - invoice_total_amt_excl_tax)", true)
                .HasComment("GENERATED ALWAYS AS ((pfi_inv_amount_excl_tax - invoice_total_amt_excl_tax))")
                .HasColumnName("total_variance_amount");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.InvoiceMatchingHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoice_matching_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.InvoiceMatchingHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("invoice_matching_header_user_master_fk");

            entity.HasOne(d => d.CreditTerm).WithMany(p => p.InvoiceMatchingHeaders)
                .HasForeignKey(d => d.CreditTermId)
                .HasConstraintName("invoice_matching_header_credit_term_master_fk");

            entity.HasOne(d => d.Currency).WithMany(p => p.InvoiceMatchingHeaders)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoice_matching_header_currency_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.InvoiceMatchingHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoice_matching_header_store_master_fk");

            entity.HasOne(d => d.SupplierContract).WithMany(p => p.InvoiceMatchingHeaders)
                .HasForeignKey(d => d.SupplierContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoice_matching_header_supplier_contract_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.InvoiceMatchingHeaders)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoice_matching_header_supplier_master_fk");

            entity.HasOne(d => d.TaxRate).WithMany(p => p.InvoiceMatchingHeaders)
                .HasForeignKey(d => d.TaxRateId)
                .HasConstraintName("invoice_matching_header_tax_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.InvoiceMatchingHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("invoice_matching_header_user_updated_master_fk");
        });

        modelBuilder.Entity<InvoiceMatchingInvoice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("invoice_matching_lc_invoices_pk");

            entity.ToTable("invoice_matching_invoices");

            entity.HasIndex(e => e.InvoiceNumber, "invoice_matching_invoices_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('invoice_matching_lc_invoices_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.AmountExclTax)
                .HasPrecision(12, 4)
                .HasColumnName("amount_excl_tax");
            entity.Property(e => e.AmountInclTax)
                .HasPrecision(12, 4)
                .HasComment("(Amount without tax + Tax Amount)  Auto populate")
                .HasColumnName("amount_incl_tax");
            entity.Property(e => e.InvoiceDate).HasColumnName("invoice_date");
            entity.Property(e => e.InvoiceMatchingId).HasColumnName("invoice_matching_id");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(100)
                .HasColumnName("invoice_number");
            entity.Property(e => e.InvoiceReceivedDate).HasColumnName("invoice_received_date");
            entity.Property(e => e.TaxAmount)
                .HasPrecision(12, 2)
                .HasComment("To display tax amount based on supplier contract (Tax/Non-Tax)\r\nAuto populate from tax percentage")
                .HasColumnName("tax_amount");
            entity.Property(e => e.TaxId)
                .HasComment("Auto populate from Supplier Contract")
                .HasColumnName("tax_id");
            entity.Property(e => e.TaxRatePercentage)
                .HasPrecision(5, 2)
                .HasComment("Auto populate from Supplier Contract")
                .HasColumnName("tax_rate_percentage");

            entity.HasOne(d => d.InvoiceMatching).WithMany(p => p.InvoiceMatchingInvoices)
                .HasForeignKey(d => d.InvoiceMatchingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoice_matching_lc_invoices_invoice_matching_header_fk");

            entity.HasOne(d => d.Tax).WithMany(p => p.InvoiceMatchingInvoices)
                .HasForeignKey(d => d.TaxId)
                .HasConstraintName("invoice_matching_invoices_tax_master_fk");
        });

        modelBuilder.Entity<InvoiceMatchingProformaInvoice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("invoice_matching_detail_pk");

            entity.ToTable("invoice_matching_proforma_invoice");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('invoice_matching_detail_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.AmountExclTax)
                .HasPrecision(12, 2)
                .HasComment("(Quantity * Unit Cost) Auto Populate")
                .HasColumnName("amount_excl_tax");
            entity.Property(e => e.AmountInclTax)
                .HasPrecision(12, 2)
                .HasColumnName("amount_incl_tax");
            entity.Property(e => e.FocQty)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("foc_qty");
            entity.Property(e => e.GrId).HasColumnName("gr_id");
            entity.Property(e => e.GrLineId).HasColumnName("gr_line_id");
            entity.Property(e => e.InvoiceMatchingId).HasColumnName("invoice_matching_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.Qty)
                .HasPrecision(12, 2)
                .HasColumnName("qty");
            entity.Property(e => e.Reason)
                .HasMaxLength(100)
                .HasComment("FOLLOW_SUPPLIER_INVOICE, FOLLOW_PROFORMA_INVOICE\r\n1.	Follow Supplier Invoice.\r\n2.	Follow Proforma Invoice.")
                .HasColumnName("reason");
            entity.Property(e => e.TaxAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("tax_amount");
            entity.Property(e => e.TaxId).HasColumnName("tax_id");
            entity.Property(e => e.TaxRatePercentage)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("tax_rate_percentage");
            entity.Property(e => e.Type)
                .HasMaxLength(30)
                .HasComment("PFI, INV")
                .HasColumnName("type");
            entity.Property(e => e.UnitCostExclTax)
                .HasPrecision(12, 2)
                .HasComment("Unit cost base on Good receiving detail (Auto populate from Inventory transaction unit cost with ref gr_line_id)")
                .HasColumnName("unit_cost_excl_tax");

            entity.HasOne(d => d.Gr).WithMany(p => p.InvoiceMatchingProformaInvoices)
                .HasForeignKey(d => d.GrId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoice_matching_proforma_invoice_good_receiving_header_fk");

            entity.HasOne(d => d.GrLine).WithMany(p => p.InvoiceMatchingProformaInvoices)
                .HasForeignKey(d => d.GrLineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoice_matching_detail_good_receiving_detail_fk");

            entity.HasOne(d => d.InvoiceMatching).WithMany(p => p.InvoiceMatchingProformaInvoices)
                .HasForeignKey(d => d.InvoiceMatchingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoice_matching_detail_invoice_matching_header_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.InvoiceMatchingProformaInvoices)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoice_matching_proforma_invoice_item_master_fk");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.InvoiceMatchingProformaInvoices)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoice_matching_detail_item_store_master_fk");

            entity.HasOne(d => d.Tax).WithMany(p => p.InvoiceMatchingProformaInvoices)
                .HasForeignKey(d => d.TaxId)
                .HasConstraintName("invoice_matching_proforma_invoice_tax_master_fk");
        });

        modelBuilder.Entity<ItemBarcodeMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_barcodes_pk");

            entity.ToTable("item_barcode_map");

            entity.HasIndex(e => e.Barcode, "item_barcodes_barcode_idx");

            entity.HasIndex(e => e.Barcode, "item_barcodes_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('item_barcodes_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.Barcode)
                .HasMaxLength(20)
                .HasComment("Allow only 13 digits")
                .HasColumnName("barcode");
            entity.Property(e => e.BarcodeType)
                .HasMaxLength(20)
                .HasComment("IN_HOUSE_BARCODE, SUPPLIER_BARCODE\r\n •	In-House Barcode: displayed this when the barcode is auto-generated by ERP during item registration.\r\n•	Supplier Barcode: displayed this where the barcode is manually added by the user.")
                .HasColumnName("barcode_type");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsPrimaryBarcode)
                .HasDefaultValue(false)
                .HasColumnName("is_primary_barcode");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.ItemBarcodeMapCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("item_barcodes_user_master_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.ItemBarcodeMaps)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_barcodes_item_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.ItemBarcodeMapUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("item_barcodes_user_master_updated_fk");
        });

        modelBuilder.Entity<ItemCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_categories_pk");

            entity.ToTable("item_categories");

            entity.HasIndex(e => e.CategoryCode, "item_categories_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CategoryCode)
                .HasMaxLength(20)
                .HasColumnName("category_code");
            entity.Property(e => e.CategoryDescription)
                .HasMaxLength(150)
                .HasColumnName("category_description");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ItemDepartmentId)
                .ValueGeneratedOnAdd()
                .HasColumnName("item_department_id");
            entity.Property(e => e.ItemDivisionId).HasColumnName("item_division_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.ItemDepartment).WithMany(p => p.ItemCategories)
                .HasForeignKey(d => d.ItemDepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_categories_item_departments_fk");

            entity.HasOne(d => d.ItemDivision).WithMany(p => p.ItemCategories)
                .HasForeignKey(d => d.ItemDivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_categories_item_divisions_fk");
        });

        modelBuilder.Entity<ItemComponentMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_postpack_map_pk");

            entity.ToTable("item_component_map");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('item_postpack_map_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.ComponentItemId)
                .HasComment("-- child (general item)")
                .HasColumnName("component_item_id");
            entity.Property(e => e.ComponentType)
                .HasMaxLength(50)
                .HasComment("POSTPACK, BUNDLE, BOM")
                .HasColumnName("component_type");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ItemId)
                .HasComment("-- parent (the master item)")
                .HasColumnName("item_id");
            entity.Property(e => e.RequiredQty)
                .HasPrecision(12, 2)
                .HasColumnName("required_qty");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.ComponentItem).WithMany(p => p.ItemComponentMapComponentItems)
                .HasForeignKey(d => d.ComponentItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_component_map_item_component_master_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.ItemComponentMapItems)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_component_map_item_master_fk");
        });

        modelBuilder.Entity<ItemCostLedger>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_cost_ledger_pk");

            entity.ToTable("item_cost_ledger");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CostVarianceAmount)
                .HasPrecision(12, 4)
                .HasComment("The total variance amount that resulted from the transaction (e.g., the difference between GR cost and Invoice Matching final cost).")
                .HasColumnName("cost_variance_amount");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.EffectiveDateTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("effective_date_time");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.MovementType)
                .HasMaxLength(20)
                .HasComment("The event type that impacted the cost (e.g., 'GR' for Goods Receiving, 'IM' for Invoice Matching, 'CC' for Cost Change).")
                .HasColumnName("movement_type");
            entity.Property(e => e.NewMvc)
                .HasPrecision(12, 4)
                .HasComment("The calculated Moving Average Cost after this transaction.")
                .HasColumnName("new_mvc");
            entity.Property(e => e.OldMvc)
                .HasPrecision(12, 4)
                .HasComment("The Moving Average Cost before this transaction.")
                .HasColumnName("old_mvc");
            entity.Property(e => e.SourceDocumentId).HasColumnName("source_document_id");
            entity.Property(e => e.SourceDocumentType)
                .HasMaxLength(20)
                .HasComment("Identifies the table/module for the source_document_id (e.g., 'GR_HEADER', 'INV_MATCH_HEADER', 'COST_CHG_HEADER').")
                .HasColumnName("source_document_type");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.ItemCostLedgers)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_cost_ledger_item_store_master_fk");
        });

        modelBuilder.Entity<ItemDepartment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_departments_pk");

            entity.ToTable("item_departments");

            entity.HasIndex(e => e.DepartmentCode, "item_departments_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DepartmentCode)
                .HasMaxLength(20)
                .HasColumnName("department_code");
            entity.Property(e => e.DepartmentDescription)
                .HasMaxLength(150)
                .HasColumnName("department_description");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ItemDivisionId).HasColumnName("item_division_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.ItemDivision).WithMany(p => p.ItemDepartments)
                .HasForeignKey(d => d.ItemDivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_departments_item_divisions_fk");
        });

        modelBuilder.Entity<ItemDivision>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_divisions_pk");

            entity.ToTable("item_divisions");

            entity.HasIndex(e => e.DivisionCode, "item_divisions_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(10)
                .HasColumnName("division_code");
            entity.Property(e => e.DivisionDescription)
                .HasMaxLength(150)
                .HasColumnName("division_description");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.ItemDivisions)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_divisions_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.ItemDivisionCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("item_divisions_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.ItemDivisionUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("item_divisions_user_master_fk_1");
        });

        modelBuilder.Entity<ItemGroupDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_group_detail_pk");

            entity.ToTable("item_group_detail");

            entity.HasIndex(e => new { e.ItemGroupId, e.ItemId }, "item_group_detail_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ItemGroupId).HasColumnName("item_group_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");

            entity.HasOne(d => d.ItemGroup).WithMany(p => p.ItemGroupDetails)
                .HasForeignKey(d => d.ItemGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_group_detail_item_group_header_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.ItemGroupDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_group_detail_item_master_fk");
        });

        modelBuilder.Entity<ItemGroupHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_groups_pk");

            entity.ToTable("item_group_header");

            entity.HasIndex(e => e.ItemGroupId, "item_groups_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('item_groups_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ItemGroupId)
                .HasMaxLength(30)
                .HasColumnName("item_group_id");
            entity.Property(e => e.ItemGroupName)
                .HasMaxLength(250)
                .HasColumnName("item_group_name");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.ItemGroupHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("item_group_header_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.ItemGroupHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("item_group_header_user_updated_master_fk");
        });

        modelBuilder.Entity<ItemImage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_images_pk");

            entity.ToTable("item_images");

            entity.HasIndex(e => e.ItemId, "item_image_is_primary_unique")
                .IsUnique()
                .HasFilter("(is_primary = true)");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FileLocationId).HasColumnName("file_location_id");
            entity.Property(e => e.IsPrimary)
                .HasDefaultValue(false)
                .HasColumnName("is_primary");
            entity.Property(e => e.ItemId).HasColumnName("item_id");

            entity.HasOne(d => d.FileLocation).WithMany(p => p.ItemImages)
                .HasForeignKey(d => d.FileLocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_images_file_locations_fk");

            entity.HasOne(d => d.Item).WithOne(p => p.ItemImage)
                .HasForeignKey<ItemImage>(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_images_item_master_fk");
        });

        modelBuilder.Entity<ItemMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_master_pk");

            entity.ToTable("item_master");

            entity.HasIndex(e => e.ItemCode, "item_master_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchControlItem)
                .HasMaxLength(20)
                .HasComment("NO_CONTROL, BATCH_CONTROL\r\n•	No Control: select this when the item not required for batch control.\r\n•	Batch Control: select this option when the item requires for batch control by batch ID and expiry date. Once flag as ‘batch and expiry date’, batch information of the item is mandatory for every transaction.")
                .HasColumnName("batch_control_item");
            entity.Property(e => e.BatchRetentionDays).HasColumnName("batch_retention_days");
            entity.Property(e => e.BrandId).HasColumnName("brand_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DeliveryMartPriceId)
                .HasComment("Auto populate from item selling price map primary")
                .HasColumnName("delivery_mart_price_id");
            entity.Property(e => e.EffectiveEndDate).HasColumnName("effective_end_date");
            entity.Property(e => e.EffectiveStartDate).HasColumnName("effective_start_date");
            entity.Property(e => e.HoldOrderFromDate).HasColumnName("hold_order_from_date");
            entity.Property(e => e.HoldOrderToDate).HasColumnName("hold_order_to_date");
            entity.Property(e => e.InventoryType)
                .HasMaxLength(20)
                .HasComment("INVENTORY,NON_INVENTORY\r\n\r\n•	Inventory:  select this option if the item required to trace inventory.\r\n•	Non-Inventory: select this option if the item not required to trace inventory.")
                .HasColumnName("inventory_type");
            entity.Property(e => e.IsAutoOrderStore)
                .HasDefaultValue(false)
                .HasComment("•	Yes: select this option when the item needs to be included during store auto ordering suggestion.\r\n•	No: select this option when the item does not need to be included during store auto order suggestion. (default “No”)")
                .HasColumnName("is_auto_order_store");
            entity.Property(e => e.IsAutoOrderWarehouse)
                .HasDefaultValue(false)
                .HasComment("•	Yes: select this option when the item needs to be included during warehouse auto ordering suggestion.\r\n•	No: select this option when the item does not need to be included during warehouse auto order suggestion. (default “No”)")
                .HasColumnName("is_auto_order_warehouse");
            entity.Property(e => e.IsDeliveryMart)
                .HasDefaultValue(false)
                .HasComment("•	Yes: select this option when the item is defines as delivery mart item. Once flag as Yes, system will download the respective item to registered Delivery Mart platform (e.g., CMMB, Grabmart, ...).\r\n•	No: select this option when the item is not a delivery mart item. Once flag as No, the respective item will not download to registered Delivery Mart platform. (default “No”)")
                .HasColumnName("is_delivery_mart");
            entity.Property(e => e.IsOnline)
                .HasDefaultValue(false)
                .HasComment("•	Yes: select this option when the item is an online item.\r\n•	No: select this option when the item is not an online item. (default “No”)")
                .HasColumnName("is_online");
            entity.Property(e => e.IsOrdering)
                .HasDefaultValue(false)
                .HasColumnName("is_ordering");
            entity.Property(e => e.IsPosControlBatch)
                .HasDefaultValue(false)
                .HasComment("•	Yes: select this option when the item is required POS system to capture and control the batch information.")
                .HasColumnName("is_pos_control_batch");
            entity.Property(e => e.IsReturnable)
                .HasDefaultValue(false)
                .HasColumnName("is_returnable");
            entity.Property(e => e.IsSelling)
                .HasDefaultValue(false)
                .HasColumnName("is_selling");
            entity.Property(e => e.ItemBarcodePrimaryId)
                .HasComment("Auto populate from item barcode map primary")
                .HasColumnName("item_barcode_primary_id");
            entity.Property(e => e.ItemCategoryId).HasColumnName("item_category_id");
            entity.Property(e => e.ItemCode)
                .HasMaxLength(15)
                .HasColumnName("item_code");
            entity.Property(e => e.ItemColor)
                .HasMaxLength(100)
                .HasColumnName("item_color");
            entity.Property(e => e.ItemDepartmentId).HasColumnName("item_department_id");
            entity.Property(e => e.ItemDescriptionEn)
                .HasMaxLength(200)
                .HasColumnName("item_description_en");
            entity.Property(e => e.ItemDescriptionKh)
                .HasMaxLength(200)
                .HasColumnName("item_description_kh");
            entity.Property(e => e.ItemDivisionId).HasColumnName("item_division_id");
            entity.Property(e => e.ItemImagePrimaryId)
                .HasComment("Auto populate from primary item images")
                .HasColumnName("item_image_primary_id");
            entity.Property(e => e.ItemModel)
                .HasMaxLength(100)
                .HasColumnName("item_model");
            entity.Property(e => e.ItemReturnPolicyId).HasColumnName("item_return_policy_id");
            entity.Property(e => e.ItemSeasonCode)
                .HasMaxLength(100)
                .HasColumnName("item_season_code");
            entity.Property(e => e.ItemSegmentId).HasColumnName("item_segment_id");
            entity.Property(e => e.ItemSize)
                .HasMaxLength(100)
                .HasColumnName("item_size");
            entity.Property(e => e.ItemStyleCode)
                .HasMaxLength(100)
                .HasColumnName("item_style_code");
            entity.Property(e => e.ItemSubCategoryId).HasColumnName("item_sub_category_id");
            entity.Property(e => e.ItemSupplierPrimaryId)
                .HasComment("Auto populate from item supplier map primary")
                .HasColumnName("item_supplier_primary_id");
            entity.Property(e => e.ItemType)
                .HasMaxLength(20)
                .HasComment("GENERAL, POSTPACK, BOM, BUNDLE")
                .HasColumnName("item_type");
            entity.Property(e => e.MerchandiseType)
                .HasMaxLength(20)
                .HasComment("DIRECT_PURCHASE, CONSIGNMENT")
                .HasColumnName("merchandise_type");
            entity.Property(e => e.OrderUnit)
                .HasPrecision(12, 2)
                .HasColumnName("order_unit");
            entity.Property(e => e.OutletPriceId)
                .HasComment("Auto populate from item selling price map primary")
                .HasColumnName("outlet_price_id");
            entity.Property(e => e.PromotionGroupId).HasColumnName("promotion_group_id");
            entity.Property(e => e.QtyPerCase)
                .HasPrecision(12, 2)
                .HasColumnName("qty_per_case");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'ACTIVE'::character varying")
                .HasComment("IN_PROGRESS, ACTIVE, DEACTIVATE, HOLD_ORDER, STOP_SELLING, DISCONTINUE\r\n\r\n1. In Progress: The item is not yet completed the setup process. \r\n2. Active: The item is available for all transactions and can be sold or used in processes normally. \r\n3. Deactivate: The item is temporarily disabled and cannot be used in transactions until reactivated. \r\n4. Hold Order: The item can exist in the system, but cannot be included in new orders temporarily. \r\n5. Stop Selling: The item is no longer available for sale, but existing stock and historical transactions remain. \r\n6. Discontinue: The item is permanently removed from active use and is not available for future transactions.")
                .HasColumnName("status");
            entity.Property(e => e.UomId).HasColumnName("uom_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");
            entity.Property(e => e.WholesalePriceId)
                .HasComment("Auto populate from item selling price map primary")
                .HasColumnName("wholesale_price_id");

            entity.HasOne(d => d.Brand).WithMany(p => p.ItemMasters)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("item_master_brand_master_fk");

            entity.HasOne(d => d.DeliveryMartPrice).WithMany(p => p.ItemMasterDeliveryMartPrices)
                .HasForeignKey(d => d.DeliveryMartPriceId)
                .HasConstraintName("item_master_item_selling_delivery_mart_price_map_fk");

            entity.HasOne(d => d.ItemBarcodePrimary).WithMany(p => p.ItemMasters)
                .HasForeignKey(d => d.ItemBarcodePrimaryId)
                .HasConstraintName("item_master_item_barcodes_fk");

            entity.HasOne(d => d.ItemCategory).WithMany(p => p.ItemMasters)
                .HasForeignKey(d => d.ItemCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_master_item_categories_fk");

            entity.HasOne(d => d.ItemDepartment).WithMany(p => p.ItemMasters)
                .HasForeignKey(d => d.ItemDepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_master_item_departments_fk");

            entity.HasOne(d => d.ItemDivision).WithMany(p => p.ItemMasters)
                .HasForeignKey(d => d.ItemDivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_master_item_divisions_fk");

            entity.HasOne(d => d.ItemImagePrimary).WithMany(p => p.ItemMasters)
                .HasForeignKey(d => d.ItemImagePrimaryId)
                .HasConstraintName("item_master_item_images_fk");

            entity.HasOne(d => d.ItemReturnPolicy).WithMany(p => p.ItemMasters)
                .HasForeignKey(d => d.ItemReturnPolicyId)
                .HasConstraintName("item_master_item_return_policy_fk");

            entity.HasOne(d => d.ItemSegment).WithMany(p => p.ItemMasters)
                .HasForeignKey(d => d.ItemSegmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_master_item_segments_fk");

            entity.HasOne(d => d.ItemSubCategory).WithMany(p => p.ItemMasters)
                .HasForeignKey(d => d.ItemSubCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_master_item_sub_categories_fk");

            entity.HasOne(d => d.ItemSupplierPrimary).WithMany(p => p.ItemMasters)
                .HasForeignKey(d => d.ItemSupplierPrimaryId)
                .HasConstraintName("item_master_item_supplier_map_fk");

            entity.HasOne(d => d.OutletPrice).WithMany(p => p.ItemMasterOutletPrices)
                .HasForeignKey(d => d.OutletPriceId)
                .HasConstraintName("item_master_item_selling_price_map_fk");

            entity.HasOne(d => d.PromotionGroup).WithMany(p => p.ItemMasters)
                .HasForeignKey(d => d.PromotionGroupId)
                .HasConstraintName("item_master_promotion_group_fk");

            entity.HasOne(d => d.Uom).WithMany(p => p.ItemMasters)
                .HasForeignKey(d => d.UomId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_master_uom_master_fk");

            entity.HasOne(d => d.WholesalePrice).WithMany(p => p.ItemMasterWholesalePrices)
                .HasForeignKey(d => d.WholesalePriceId)
                .HasConstraintName("item_master_item_selling_wholesale_price_map_fk");
        });

        modelBuilder.Entity<ItemReturnPolicy>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_return_policy_pk");

            entity.ToTable("item_return_policy");

            entity.HasIndex(e => e.PolicyDescription, "item_return_policy_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.PolicyDescription).HasColumnName("policy_description");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");
        });

        modelBuilder.Entity<ItemSegment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_segments_pk");

            entity.ToTable("item_segments");

            entity.HasIndex(e => e.SegmentCode, "item_segments_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ItemCategoryId).HasColumnName("item_category_id");
            entity.Property(e => e.ItemDepartmentId).HasColumnName("item_department_id");
            entity.Property(e => e.ItemDivisionId).HasColumnName("item_division_id");
            entity.Property(e => e.ItemSubCategoryId).HasColumnName("item_sub_category_id");
            entity.Property(e => e.SegmentCode)
                .HasMaxLength(20)
                .HasColumnName("segment_code");
            entity.Property(e => e.SegmentDescription)
                .HasMaxLength(100)
                .HasColumnName("segment_description");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.ItemCategory).WithMany(p => p.ItemSegments)
                .HasForeignKey(d => d.ItemCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_segments_item_categories_fk");

            entity.HasOne(d => d.ItemDepartment).WithMany(p => p.ItemSegments)
                .HasForeignKey(d => d.ItemDepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_segments_item_departments_fk");

            entity.HasOne(d => d.ItemDivision).WithMany(p => p.ItemSegments)
                .HasForeignKey(d => d.ItemDivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_segments_item_divisions_fk");

            entity.HasOne(d => d.ItemSubCategory).WithMany(p => p.ItemSegments)
                .HasForeignKey(d => d.ItemSubCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_segments_item_sub_categories_fk");
        });

        modelBuilder.Entity<ItemSellingPriceMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_selling_price_pk");

            entity.ToTable("item_selling_price_map");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('item_selling_price_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.GrossMargin)
                .HasPrecision(12, 4)
                .HasComment("Formula:\r\nGross Margin = ((Price Inc. Tax – Unit Cost Excl. Tax) / Price Inc. Tax) * 100")
                .HasColumnName("gross_margin");
            entity.Property(e => e.GrossMargin2dp)
                .HasPrecision(12, 2)
                .HasComment("Formula:\r\nGross Margin = ((Price Inc. Tax – Unit Cost Excl. Tax) / Price Inc. Tax) * 100")
                .HasColumnName("gross_margin_2dp");
            entity.Property(e => e.IsPrimary)
                .HasDefaultValue(false)
                .HasColumnName("is_primary");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.NetMargin)
                .HasPrecision(12, 4)
                .HasComment("Formula: Net Margin = ((Price Exc. Tax – Unit Cost Excl. Tax) / Price Exc. Tax) * 100")
                .HasColumnName("net_margin");
            entity.Property(e => e.NetMargin2dp)
                .HasPrecision(12, 2)
                .HasComment("Formula: Net Margin = ((Price Exc. Tax – Unit Cost Excl. Tax) / Price Exc. Tax) * 100")
                .HasColumnName("net_margin_2dp");
            entity.Property(e => e.PriceExcTax)
                .HasPrecision(12, 4)
                .HasComment("Formula: Price Exc. Tax = (Price Inc. Tax – (Price Inc. Tax * Retail Tax Rate))")
                .HasColumnName("price_exc_tax");
            entity.Property(e => e.PriceExcTax2dp)
                .HasPrecision(12, 2)
                .HasComment("Formula: Price Exc. Tax = (Price Inc. Tax – (Price Inc. Tax * Retail Tax Rate))")
                .HasColumnName("price_exc_tax_2dp");
            entity.Property(e => e.PriceIncTax)
                .HasPrecision(12, 2)
                .HasComment("To input selling price, include tax, outlet price, wholesale, and delivery mart.")
                .HasColumnName("price_inc_tax");
            entity.Property(e => e.SellPrice)
                .HasPrecision(12, 2)
                .HasColumnName("sell_price");
            entity.Property(e => e.SellingPriceType)
                .HasMaxLength(50)
                .HasComment("OUTLET_PRICE, WHOLESALE_PRICE, DELIVERY_MART_PRICE")
                .HasColumnName("selling_price_type");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.TaxRateId)
                .HasComment("To select the retail tax rate of the item.\r\nThe available options are displayed based on Tax Master (Output Type)")
                .HasColumnName("tax_rate_id");
            entity.Property(e => e.TaxRatePercentage)
                .HasPrecision(5, 2)
                .HasComment("Auto populate from Tax ID")
                .HasColumnName("tax_rate_percentage");
            entity.Property(e => e.UnitCostExclTax)
                .HasPrecision(12, 4)
                .HasComment("Auto populate from Primary Supplier Contract tax")
                .HasColumnName("unit_cost_excl_tax");
            entity.Property(e => e.UnitCostExclTax2dp)
                .HasPrecision(12, 2)
                .HasComment("Auto populate from Primary Supplier Contract tax")
                .HasColumnName("unit_cost_excl_tax_2dp");
            entity.Property(e => e.UnitCostExclTaxId)
                .HasComment("Auto populate from Primary Supplier Contract tax")
                .HasColumnName("unit_cost_excl_tax_id");

            entity.HasOne(d => d.Item).WithMany(p => p.ItemSellingPriceMaps)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_selling_price_map_item_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.ItemSellingPriceMaps)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_selling_price_map_store_master_fk");

            entity.HasOne(d => d.TaxRate).WithMany(p => p.ItemSellingPriceMapTaxRates)
                .HasForeignKey(d => d.TaxRateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_selling_price_map_tax_master_fk");

            entity.HasOne(d => d.UnitCostExclTaxNavigation).WithMany(p => p.ItemSellingPriceMapUnitCostExclTaxNavigations)
                .HasForeignKey(d => d.UnitCostExclTaxId)
                .HasConstraintName("item_selling_price_map_unit_cost_excl_tax_master_fk");
        });

        modelBuilder.Entity<ItemStoreMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_store_master_pk");

            entity.ToTable("item_store_map");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('item_store_master_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsSyncPos)
                .HasDefaultValue(false)
                .HasColumnName("is_sync_pos");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ItemSellingDeliveryMartPrimaryId).HasColumnName("item_selling_delivery_mart_primary_id");
            entity.Property(e => e.ItemSellingPricePrimaryId).HasColumnName("item_selling_price_primary_id");
            entity.Property(e => e.ItemSellingWholesalePrimaryId).HasColumnName("item_selling_wholesale_primary_id");
            entity.Property(e => e.ItemSupplierPrimaryId).HasColumnName("item_supplier_primary_id");
            entity.Property(e => e.StoreGroupId).HasColumnName("store_group_id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");

            entity.HasOne(d => d.Item).WithMany(p => p.ItemStoreMaps)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_store_master_item_master_fk");

            entity.HasOne(d => d.ItemSellingDeliveryMartPrimary).WithMany(p => p.ItemStoreMapItemSellingDeliveryMartPrimaries)
                .HasForeignKey(d => d.ItemSellingDeliveryMartPrimaryId)
                .HasConstraintName("item_store_map_item_selling_price_delivery_mart_map_fk");

            entity.HasOne(d => d.ItemSellingPricePrimary).WithMany(p => p.ItemStoreMapItemSellingPricePrimaries)
                .HasForeignKey(d => d.ItemSellingPricePrimaryId)
                .HasConstraintName("item_store_map_item_selling_price_map_fk");

            entity.HasOne(d => d.ItemSellingWholesalePrimary).WithMany(p => p.ItemStoreMapItemSellingWholesalePrimaries)
                .HasForeignKey(d => d.ItemSellingWholesalePrimaryId)
                .HasConstraintName("item_store_map_item_selling_price_wholesale_map_fk");

            entity.HasOne(d => d.ItemSupplierPrimary).WithMany(p => p.ItemStoreMaps)
                .HasForeignKey(d => d.ItemSupplierPrimaryId)
                .HasConstraintName("item_store_map_item_supplier_map_fk");

            entity.HasOne(d => d.StoreGroup).WithMany(p => p.ItemStoreMaps)
                .HasForeignKey(d => d.StoreGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_store_map_store_groups_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.ItemStoreMaps)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_store_master_store_master_fk");
        });

        modelBuilder.Entity<ItemSubCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_sub_categories_pk");

            entity.ToTable("item_sub_categories");

            entity.HasIndex(e => e.SubCategoryCode, "item_sub_categories_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ItemCategoryId).HasColumnName("item_category_id");
            entity.Property(e => e.ItemDepartmentId).HasColumnName("item_department_id");
            entity.Property(e => e.ItemDivisionId).HasColumnName("item_division_id");
            entity.Property(e => e.SubCategoryCode)
                .HasMaxLength(20)
                .HasColumnName("sub_category_code");
            entity.Property(e => e.SubCategoryDescription)
                .HasMaxLength(150)
                .HasColumnName("sub_category_description");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.ItemCategory).WithMany(p => p.ItemSubCategories)
                .HasForeignKey(d => d.ItemCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_sub_categories_item_categories_fk");

            entity.HasOne(d => d.ItemDepartment).WithMany(p => p.ItemSubCategories)
                .HasForeignKey(d => d.ItemDepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_sub_categories_item_departments_fk");

            entity.HasOne(d => d.ItemDivision).WithMany(p => p.ItemSubCategories)
                .HasForeignKey(d => d.ItemDivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_sub_categories_item_divisions_fk");
        });

        modelBuilder.Entity<ItemSupplierMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_supplier_contract_map_pk");

            entity.ToTable("item_supplier_map");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('item_supplier_contract_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CostChangeId).HasColumnName("cost_change_id");
            entity.Property(e => e.CostChangeType)
                .HasMaxLength(50)
                .HasColumnName("cost_change_type");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsPrimary)
                .HasDefaultValue(false)
                .HasColumnName("is_primary");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.PurchaseTaxId)
                .HasComment("Auto populate from supplier")
                .HasColumnName("purchase_tax_id");
            entity.Property(e => e.PurchaseTaxRatePercentage)
                .HasPrecision(5, 2)
                .HasComment("Auto populate from supplier")
                .HasColumnName("purchase_tax_rate_percentage");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.SupplierContractId).HasColumnName("supplier_contract_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.UnitCostExclTax)
                .HasPrecision(12, 4)
                .HasComment("To input the item unit cost excluding tax that is agreed by the supplier.")
                .HasColumnName("unit_cost_excl_tax");
            entity.Property(e => e.UnitCostExclTax2dp)
                .HasPrecision(12, 2)
                .HasComment("Auto generate from unit_cost_incl_tax")
                .HasColumnName("unit_cost_excl_tax_2dp");
            entity.Property(e => e.UnitCostInclTax)
                .HasPrecision(12, 4)
                .HasComment("Formula:\r\nUnit Cost Incl. Tax = (Unit Cost Excl. Tax + (Unit Cost Excl. Tax * Purchase Tax Rate))")
                .HasColumnName("unit_cost_incl_tax");
            entity.Property(e => e.UnitCostInclTax2dp)
                .HasPrecision(12, 2)
                .HasComment("Auto generate from unit_cost_excl_tax")
                .HasColumnName("unit_cost_incl_tax_2dp");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CostChange).WithMany(p => p.ItemSupplierMaps)
                .HasForeignKey(d => d.CostChangeId)
                .HasConstraintName("item_supplier_map_cost_change_header_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.ItemSupplierMaps)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_supplier_contract_item_master_fk");

            entity.HasOne(d => d.PurchaseTax).WithMany(p => p.ItemSupplierMaps)
                .HasForeignKey(d => d.PurchaseTaxId)
                .HasConstraintName("item_supplier_map_purchase_tax_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.ItemSupplierMaps)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_supplier_map_store_master_fk");

            entity.HasOne(d => d.SupplierContract).WithMany(p => p.ItemSupplierMaps)
                .HasForeignKey(d => d.SupplierContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_supplier_contract_supplier_contract_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.ItemSupplierMaps)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_supplier_contract_supplier_master_fk");
        });

        modelBuilder.Entity<LandingCostAllocationDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("landing_cost_allocation_detail_pk");

            entity.ToTable("landing_cost_allocation_detail");

            entity.HasIndex(e => new { e.SupplierContractId, e.LandingCostAllocationId }, "landing_cost_allocation_detail_contract_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasPrecision(12, 2)
                .HasColumnName("amount");
            entity.Property(e => e.LandingCostAllocationId).HasColumnName("landing_cost_allocation_id");
            entity.Property(e => e.LandingCostFactorId).HasColumnName("landing_cost_factor_id");
            entity.Property(e => e.SupplierContractId).HasColumnName("supplier_contract_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");

            entity.HasOne(d => d.LandingCostAllocation).WithMany(p => p.LandingCostAllocationDetails)
                .HasForeignKey(d => d.LandingCostAllocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("landing_cost_allocation_detail_landing_cost_allocation_header_f");

            entity.HasOne(d => d.LandingCostFactor).WithMany(p => p.LandingCostAllocationDetails)
                .HasForeignKey(d => d.LandingCostFactorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("landing_cost_allocation_detail_landing_cost_factor_fk");

            entity.HasOne(d => d.SupplierContract).WithMany(p => p.LandingCostAllocationDetails)
                .HasForeignKey(d => d.SupplierContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("landing_cost_allocation_detail_supplier_contract_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.LandingCostAllocationDetails)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("landing_cost_allocation_detail_supplier_master_fk");
        });

        modelBuilder.Entity<LandingCostAllocationHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("landing_cost_allocation_header_pk");

            entity.ToTable("landing_cost_allocation_header");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ApprovedByUserId).HasColumnName("approved_by_user_id");
            entity.Property(e => e.ApprovedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("approved_date");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DocumentNo)
                .HasMaxLength(20)
                .HasComment("Auto generated")
                .HasColumnName("document_no");
            entity.Property(e => e.GrId).HasColumnName("gr_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasComment("PENDING, PROCESSING, UPDATED, CANCELLED")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(12, 2)
                .HasComment("Auto recal from detail")
                .HasColumnName("total_amount");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.ApprovedByUser).WithMany(p => p.LandingCostAllocationHeaderApprovedByUsers)
                .HasForeignKey(d => d.ApprovedByUserId)
                .HasConstraintName("landing_cost_allocation_header_user_approved_master_fk");

            entity.HasOne(d => d.Company).WithMany(p => p.LandingCostAllocationHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("landing_cost_allocation_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.LandingCostAllocationHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("landing_cost_allocation_header_user_master_fk");

            entity.HasOne(d => d.Gr).WithMany(p => p.LandingCostAllocationHeaders)
                .HasForeignKey(d => d.GrId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("landing_cost_allocation_header_good_receiving_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.LandingCostAllocationHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("landing_cost_allocation_header_store_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.LandingCostAllocationHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("landing_cost_allocation_header_user_updated_master_fk");
        });

        modelBuilder.Entity<LandingCostFactor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("landing_costs_pk");

            entity.ToTable("landing_cost_factor");

            entity.HasIndex(e => e.GlMappingCode, "landing_cost_factor_gl_mapping_code_unique").IsUnique();

            entity.HasIndex(e => e.LcfCode, "landing_cost_factor_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('landing_costs_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DeliveryTerms)
                .HasMaxLength(50)
                .HasComment("FOB,CIF,C_F,EX_FACTORY,CFA,DDU,GENERAL")
                .HasColumnName("delivery_terms");
            entity.Property(e => e.GlMappingCode)
                .HasMaxLength(50)
                .HasColumnName("gl_mapping_code");
            entity.Property(e => e.GoodsType)
                .HasMaxLength(50)
                .HasComment("SOFT_GOODS, HARD_GOODS")
                .HasColumnName("goods_type");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LcfCode)
                .HasMaxLength(10)
                .HasColumnName("lcf_code");
            entity.Property(e => e.LcfDescription)
                .HasMaxLength(150)
                .HasColumnName("lcf_description");
            entity.Property(e => e.TransportType)
                .HasMaxLength(50)
                .HasComment("AIR_FREIGHT, LAND_FREIGHT, SEA_FREIGHT")
                .HasColumnName("transport_type");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");
        });

        modelBuilder.Entity<MembershipAccount>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("membership_account_pk");

            entity.ToTable("membership_account");

            entity.HasIndex(e => e.MembershipAccountId, "membership_account_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Birthday).HasColumnName("birthday");
            entity.Property(e => e.Comments).HasColumnName("comments");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CreatedStoreId).HasColumnName("created_store_id");
            entity.Property(e => e.CurrentTierId).HasColumnName("current_tier_id");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .HasColumnName("first_name");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.MembershipAccountId)
                .HasMaxLength(50)
                .HasComment("UNIQUE. Input membership account ID.")
                .HasColumnName("membership_account_id");
            entity.Property(e => e.MembershipId)
                .HasComment("SELECT MEMBERSHIP CODE")
                .HasColumnName("membership_id");
            entity.Property(e => e.Size)
                .HasMaxLength(4)
                .HasColumnName("size");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedStore).WithMany(p => p.MembershipAccounts)
                .HasForeignKey(d => d.CreatedStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("membership_account_store_master_fk");

            entity.HasOne(d => d.CurrentTier).WithMany(p => p.MembershipAccounts)
                .HasForeignKey(d => d.CurrentTierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("membership_account_membership_tier_master_fk");

            entity.HasOne(d => d.Membership).WithMany(p => p.MembershipAccounts)
                .HasForeignKey(d => d.MembershipId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("membership_account_membership_master_fk");
        });

        modelBuilder.Entity<MembershipMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("loyalty_program_pk");

            entity.ToTable("membership_master");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('loyalty_program_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsUsed)
                .HasDefaultValue(false)
                .HasColumnName("is_used");
            entity.Property(e => e.MembershipCode)
                .HasMaxLength(20)
                .HasColumnName("membership_code");
            entity.Property(e => e.MembershipName)
                .HasMaxLength(100)
                .HasColumnName("membership_name");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.MembershipMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("membership_master_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.MembershipMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("membership_master_user_updated_master_fk");
        });

        modelBuilder.Entity<MembershipTier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("membership_tier_master_pk");

            entity.ToTable("membership_tier");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('membership_tier_master_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsAllowAdditionalDiscount)
                .HasDefaultValue(false)
                .HasComment("Allow user to click to enable additional discount for member over the current active temporary price change")
                .HasColumnName("is_allow_additional_discount");
            entity.Property(e => e.IsUsed)
                .HasDefaultValue(false)
                .HasColumnName("is_used");
            entity.Property(e => e.MembershipId).HasColumnName("membership_id");
            entity.Property(e => e.ThresholdAmount)
                .HasPrecision(12, 4)
                .HasComment("Allow user to input threshold amount required to reach the membership tier")
                .HasColumnName("threshold_amount");
            entity.Property(e => e.TierDescription)
                .HasMaxLength(150)
                .HasComment("Allow user to create membership tier, default membership tier is available for membership")
                .HasColumnName("tier_description");
            entity.Property(e => e.TierDiscountPercentage)
                .HasPrecision(5, 2)
                .HasComment("Allow user to input discount percentage for all item")
                .HasColumnName("tier_discount_percentage");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.MembershipTierCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("membership_tier_user_master_fk");

            entity.HasOne(d => d.Membership).WithMany(p => p.MembershipTiers)
                .HasForeignKey(d => d.MembershipId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("membership_tier_membership_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.MembershipTierUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("membership_tier_user_updated_master_fk");
        });

        modelBuilder.Entity<MembershipTierItemMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("membership_tier_item_map_pk");

            entity.ToTable("membership_tier_item_map");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.ItemId)
                .HasComment("Allow user to exclude item that they don’t prefer to apply Tier Special Offer")
                .HasColumnName("item_id");
            entity.Property(e => e.MembershipTierId).HasColumnName("membership_tier_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.MembershipTierItemMapCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("membership_tier_item_map_user_master_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.MembershipTierItemMaps)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("membership_tier_item_map_item_master_fk");

            entity.HasOne(d => d.MembershipTier).WithMany(p => p.MembershipTierItemMaps)
                .HasForeignKey(d => d.MembershipTierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("membership_tier_item_map_membership_tier_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.MembershipTierItemMapUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("membership_tier_item_map_user_updated_master_fk");
        });

        modelBuilder.Entity<MixMatchBillDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("promotion_benefit_pk");

            entity.ToTable("mix_match_bill_detail");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('promotion_benefit_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.MaxOfferQty)
                .HasPrecision(12, 2)
                .HasComment("Maximum offer triggers for item (limit for the transaction).")
                .HasColumnName("max_offer_qty");
            entity.Property(e => e.MixMatchBillId).HasColumnName("mix_match_bill_id");
            entity.Property(e => e.OfferValue)
                .HasPrecision(12, 2)
                .HasComment("Input offer unit price value or free quantity.")
                .HasColumnName("offer_value");

            entity.HasOne(d => d.Item).WithMany(p => p.MixMatchBillDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("mix_match_bill_benefit_item_master_fk");

            entity.HasOne(d => d.MixMatchBill).WithMany(p => p.MixMatchBillDetails)
                .HasForeignKey(d => d.MixMatchBillId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("mix_match_bill_benefit_mix_match_bill_header_fk");
        });

        modelBuilder.Entity<MixMatchBillHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("promotion_header_pk_1");

            entity.ToTable("mix_match_bill_header");

            entity.HasIndex(e => e.TotalBillOfferId, "mix_match_promotion_header_unique_1").IsUnique();

            entity.HasIndex(e => e.TotalBillName, "promotion_header_unique_1").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('promotion_header_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.EndDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("end_date");
            entity.Property(e => e.Fri).HasColumnName("fri");
            entity.Property(e => e.Mon).HasColumnName("mon");
            entity.Property(e => e.Priority)
                .HasDefaultValue((short)10)
                .HasColumnName("priority");
            entity.Property(e => e.Sat).HasColumnName("sat");
            entity.Property(e => e.StartDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasComment("DRAFTED,EFFECTED")
                .HasColumnName("status");
            entity.Property(e => e.Sun).HasColumnName("sun");
            entity.Property(e => e.Threshold)
                .HasPrecision(12, 2)
                .HasColumnName("threshold");
            entity.Property(e => e.Thu).HasColumnName("thu");
            entity.Property(e => e.TotalBillName)
                .HasMaxLength(300)
                .HasColumnName("total_bill_name");
            entity.Property(e => e.TotalBillOfferId)
                .HasMaxLength(30)
                .HasColumnName("total_bill_offer_id");
            entity.Property(e => e.Tue).HasColumnName("tue");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");
            entity.Property(e => e.Wed).HasColumnName("wed");

            entity.HasOne(d => d.Company).WithMany(p => p.MixMatchBillHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("mix_match_bill_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.MixMatchBillHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("mix_match_bill_header_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.MixMatchBillHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("mix_match_bill_header_user_updated_master_fk");
        });

        modelBuilder.Entity<MixMatchBillStoreMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("mix_match_store_map_pk_1");

            entity.ToTable("mix_match_bill_store_map");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsSyncPos)
                .HasDefaultValue(false)
                .HasColumnName("is_sync_pos");
            entity.Property(e => e.MixMatchBillId).HasColumnName("mix_match_bill_id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");

            entity.HasOne(d => d.MixMatchBill).WithMany(p => p.MixMatchBillStoreMaps)
                .HasForeignKey(d => d.MixMatchBillId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("mix_match_bill_store_map_mix_match_bill_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.MixMatchBillStoreMaps)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("mix_match_bill_store_map_store_master_fk");
        });

        modelBuilder.Entity<MixMatchDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("mix_match_detail_pk");

            entity.ToTable("mix_match_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.EffectType)
                .HasMaxLength(50)
                .HasComment("NO_EFFECT, FIXED_PRICE")
                .HasColumnName("effect_type");
            entity.Property(e => e.FixedPrice)
                .HasPrecision(12, 2)
                .HasColumnName("fixed_price");
            entity.Property(e => e.ItemGroupId).HasColumnName("item_group_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.MixMatchId).HasColumnName("mix_match_id");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(12, 2)
                .HasColumnName("total_amount");
            entity.Property(e => e.TotalQty)
                .HasPrecision(12, 2)
                .HasColumnName("total_qty");
            entity.Property(e => e.TransactionCondition)
                .HasMaxLength(30)
                .HasComment("NO_TOTAL_EFFECT, TOTAL_QUANTITY, TOTAL_AMOUNT")
                .HasColumnName("transaction_condition");

            entity.HasOne(d => d.ItemGroup).WithMany(p => p.MixMatchDetails)
                .HasForeignKey(d => d.ItemGroupId)
                .HasConstraintName("mix_match_detail_item_group_header_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.MixMatchDetails)
                .HasForeignKey(d => d.ItemId)
                .HasConstraintName("mix_match_detail_item_master_fk");

            entity.HasOne(d => d.MixMatch).WithMany(p => p.MixMatchDetails)
                .HasForeignKey(d => d.MixMatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("mix_match_detail_mix_match_header_fk");
        });

        modelBuilder.Entity<MixMatchHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("promotion_header_pk");

            entity.ToTable("mix_match_header");

            entity.HasIndex(e => e.MixMatchId, "mix_match_promotion_header_unique").IsUnique();

            entity.HasIndex(e => e.MixMatchName, "promotion_header_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('promotion_header_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.EndDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("end_date");
            entity.Property(e => e.Fri).HasColumnName("fri");
            entity.Property(e => e.MixMatchId)
                .HasMaxLength(30)
                .HasColumnName("mix_match_id");
            entity.Property(e => e.MixMatchName)
                .HasMaxLength(300)
                .HasColumnName("mix_match_name");
            entity.Property(e => e.Mon).HasColumnName("mon");
            entity.Property(e => e.Priority)
                .HasDefaultValue((short)10)
                .HasColumnName("priority");
            entity.Property(e => e.Sat).HasColumnName("sat");
            entity.Property(e => e.StartDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasComment("DRAFTED,EFFECTED")
                .HasColumnName("status");
            entity.Property(e => e.Sun).HasColumnName("sun");
            entity.Property(e => e.Thu).HasColumnName("thu");
            entity.Property(e => e.Tue).HasColumnName("tue");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .HasComment("PURCHASE_AT_QUANTITY, PURCHASE_AT_AMOUNT")
                .HasColumnName("type");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");
            entity.Property(e => e.Wed).HasColumnName("wed");

            entity.HasOne(d => d.Company).WithMany(p => p.MixMatchHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("mix_match_promotion_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.MixMatchHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("mix_match_header_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.MixMatchHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("mix_match_header_user_updated_master_fk");
        });

        modelBuilder.Entity<MixMatchStoreMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("mix_match_store_map_pk");

            entity.ToTable("mix_match_store_map");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsSyncPos)
                .HasDefaultValue(false)
                .HasColumnName("is_sync_pos");
            entity.Property(e => e.MixMatchId).HasColumnName("mix_match_id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");

            entity.HasOne(d => d.MixMatch).WithMany(p => p.MixMatchStoreMaps)
                .HasForeignKey(d => d.MixMatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("mix_match_store_map_mix_match_promotion_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.MixMatchStoreMaps)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("mix_match_store_map_store_master_fk");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("notifications_pk");

            entity.ToTable("notifications");

            entity.HasIndex(e => e.ReferenceId, "notifications_reference_id_idx");

            entity.HasIndex(e => new { e.ReferenceId, e.NotificationSubType, e.UserId }, "uq_notifications_workflow_once").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActorUserId).HasColumnName("actor_user_id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.ClearOn)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("clear_on");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.DeepLink)
                .HasMaxLength(250)
                .HasColumnName("deep_link");
            entity.Property(e => e.IsCleared)
                .HasDefaultValue(false)
                .HasColumnName("is_cleared");
            entity.Property(e => e.IsRead)
                .HasDefaultValue(false)
                .HasColumnName("is_read");
            entity.Property(e => e.NotificationApp)
                .HasMaxLength(200)
                .HasDefaultValueSql("'PORTAL'::character varying")
                .HasComment("PORTAL")
                .HasColumnName("notification_app");
            entity.Property(e => e.NotificationSubType)
                .HasMaxLength(200)
                .HasDefaultValueSql("NULL::character varying")
                .HasComment("PR_SUBMITTED")
                .HasColumnName("notification_sub_type");
            entity.Property(e => e.NotificationType)
                .HasMaxLength(200)
                .HasComment("PURCHASE_REQUEST, PURCHASE_ORDER, COST_CHANGE")
                .HasColumnName("notification_type");
            entity.Property(e => e.ReadOn)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("read_on");
            entity.Property(e => e.ReferenceId).HasColumnName("reference_id");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.ActorUser).WithMany(p => p.NotificationActorUsers)
                .HasForeignKey(d => d.ActorUserId)
                .HasConstraintName("notifications_user_actor_master_fk");

            entity.HasOne(d => d.User).WithMany(p => p.NotificationUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("notifications_user_master_fk");
        });

        modelBuilder.Entity<PaymentMethodMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("payment_methods_pk");

            entity.ToTable("payment_method_master");

            entity.HasIndex(e => e.PaymentMethodCode, "payment_method_master_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CurrencyId).HasColumnName("currency_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.PaymentMethodCode)
                .HasMaxLength(10)
                .HasComment("This is the short code (e.g., 'KHR', 'USD', 'COR', 'CRC', 'CSC', 'CSG')")
                .HasColumnName("payment_method_code");
            entity.Property(e => e.PaymentMethodDescription)
                .HasMaxLength(150)
                .HasComment("Full description (e.g., 'Cash (KHR)', 'Credit Card', 'CBCB (KHQR)').")
                .HasColumnName("payment_method_description");
            entity.Property(e => e.PaymentMethodType)
                .HasMaxLength(20)
                .HasComment("CASH, BANK_TRANSFER, VOUCHER, CREDIT_CARD, SALE_ON_CREDIT, CHEQUE, OTHER,CMCB_QR")
                .HasColumnName("payment_method_type");
            entity.Property(e => e.SalesChannel)
                .HasMaxLength(100)
                .HasColumnName("sales_channel");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Currency).WithMany(p => p.PaymentMethodMasters)
                .HasForeignKey(d => d.CurrencyId)
                .HasConstraintName("payment_method_master_currency_master_fk");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("permissions_pkey");

            entity.ToTable("permissions");

            entity.HasIndex(e => new { e.NameEn, e.PermissionGroupId }, "permissions_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DisplayOrder)
                .HasDefaultValue((short)1)
                .HasColumnName("display_order");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.NameEn)
                .HasMaxLength(100)
                .HasColumnName("name_en");
            entity.Property(e => e.NameKh)
                .HasMaxLength(100)
                .HasColumnName("name_kh");
            entity.Property(e => e.PermissionGroupId).HasColumnName("permission_group_id");

            entity.HasOne(d => d.PermissionGroup).WithMany(p => p.Permissions)
                .HasForeignKey(d => d.PermissionGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_permissions_permission_group");
        });

        modelBuilder.Entity<PermissionGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("permission_groups_pkey");

            entity.ToTable("permission_groups");

            entity.HasIndex(e => e.NameEn, "permission_groups_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.NameEn)
                .HasMaxLength(100)
                .HasColumnName("name_en");
            entity.Property(e => e.NameKh)
                .HasMaxLength(100)
                .HasColumnName("name_kh");
            entity.Property(e => e.ParentId).HasColumnName("parent_id");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("permission_groups_permission_groups_fk");
        });

        modelBuilder.Entity<PrefixPart>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("prefix_part");

            entity.Property(e => e.NonTaxableCustomerPrefix)
                .HasMaxLength(10)
                .HasColumnName("non_taxable_customer_prefix");
        });

        modelBuilder.Entity<PriceChangeDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("price_change_detail_pk");

            entity.ToTable("price_change_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CurrentDeliveryMartPrice)
                .HasPrecision(12, 2)
                .HasComment("System displaying current effective delivery mart price")
                .HasColumnName("current_delivery_mart_price");
            entity.Property(e => e.CurrentPrice)
                .HasPrecision(12, 2)
                .HasComment("System displaying current effective permanent item unit store price")
                .HasColumnName("current_price");
            entity.Property(e => e.CurrentWholesalePrice)
                .HasPrecision(12, 2)
                .HasComment("System displaying current effective wholesale price")
                .HasColumnName("current_wholesale_price");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.NewDeliveryMartPrice)
                .HasPrecision(12, 2)
                .HasColumnName("new_delivery_mart_price");
            entity.Property(e => e.NewPrice)
                .HasPrecision(12, 2)
                .HasColumnName("new_price");
            entity.Property(e => e.NewWholesalePrice)
                .HasPrecision(12, 2)
                .HasColumnName("new_wholesale_price");
            entity.Property(e => e.PriceChangeId).HasColumnName("price_change_id");

            entity.HasOne(d => d.Item).WithMany(p => p.PriceChangeDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("price_change_detail_item_master_fk");

            entity.HasOne(d => d.PriceChange).WithMany(p => p.PriceChangeDetails)
                .HasForeignKey(d => d.PriceChangeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("price_change_detail_price_change_header_fk");
        });

        modelBuilder.Entity<PriceChangeHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("price_change_header_pk");

            entity.ToTable("price_change_header");

            entity.HasIndex(e => e.PriceChangeName, "price_change_header_unique").IsUnique();

            entity.HasIndex(e => e.PriceChangeId, "price_change_header_unique_1").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DiscountType)
                .HasMaxLength(10)
                .HasComment("'PERCENTAGE', 'AMOUNT'\r\n\r\n•	Percentage (Available only for Temporary transaction type)\r\n•	Amount")
                .HasColumnName("discount_type");
            entity.Property(e => e.EndDate)
                .HasComment("Effective end date and time (for 'Temporary' types).")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("end_date");
            entity.Property(e => e.IsBlockMembershipTierDiscount)
                .HasComment("Allow user to choose to allow/disallow additional the price change with membership tier discount")
                .HasColumnName("is_block_membership_tier_discount");
            entity.Property(e => e.PriceChangeId)
                .HasMaxLength(30)
                .HasColumnName("price_change_id");
            entity.Property(e => e.PriceChangeName)
                .HasMaxLength(300)
                .HasColumnName("price_change_name");
            entity.Property(e => e.Priority)
                .HasDefaultValue((short)10)
                .HasColumnName("priority");
            entity.Property(e => e.Remarks).HasColumnName("remarks");
            entity.Property(e => e.StartDate)
                .HasComment("Effective start date and time.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasComment("'DRAFTED', 'EFFECTED'")
                .HasColumnName("status");
            entity.Property(e => e.TransactionType)
                .HasMaxLength(10)
                .HasComment("'PERMANENT' or 'TEMPORARY'.\r\n\r\n•	Permanent: Effective date start from start date\r\n•	Temporary: Effective date start from start date and end on end date")
                .HasColumnName("transaction_type");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.PriceChangeHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("price_change_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.PriceChangeHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("price_change_header_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.PriceChangeHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("price_change_header_user_updated_master_fk");
        });

        modelBuilder.Entity<PriceChangeStoreMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("price_change_store_map_pk");

            entity.ToTable("price_change_store_map");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsSyncPos)
                .HasDefaultValue(false)
                .HasColumnName("is_sync_pos");
            entity.Property(e => e.PriceChangeId).HasColumnName("price_change_id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");

            entity.HasOne(d => d.PriceChange).WithMany(p => p.PriceChangeStoreMaps)
                .HasForeignKey(d => d.PriceChangeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("price_change_store_map_price_change_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.PriceChangeStoreMaps)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("price_change_store_map_store_master_fk");
        });

        modelBuilder.Entity<PromotionGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("promotion_group_pk");

            entity.ToTable("promotion_group");

            entity.HasIndex(e => e.PromotionGroupId, "promotion_group_unique").IsUnique();

            entity.HasIndex(e => e.PromotionGroupDescription, "promotion_group_unique_1").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.PromotionGroupDescription)
                .HasMaxLength(150)
                .HasColumnName("promotion_group_description");
            entity.Property(e => e.PromotionGroupId)
                .HasMaxLength(50)
                .HasColumnName("promotion_group_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.PromotionGroupCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("promotion_group_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.PromotionGroupUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("promotion_group_user_updated_master_fk");
        });

        modelBuilder.Entity<PurchaseOrderDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("purchase_order_detail_pk");

            entity.ToTable("purchase_order_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FocQty)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("Allow user to input FOC quantity per")
                .HasColumnName("foc_qty");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.LineFocReceivedQty)
                .HasPrecision(12, 2)
                .HasColumnName("line_foc_received_qty");
            entity.Property(e => e.LineFocRemainingQty)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("line_foc_remaining_qty");
            entity.Property(e => e.LineReceivedQty)
                .HasPrecision(12, 2)
                .HasColumnName("line_received_qty");
            entity.Property(e => e.LineRemainingQty)
                .HasPrecision(12, 2)
                .HasColumnName("line_remaining_qty");
            entity.Property(e => e.NetCost)
                .HasPrecision(12, 2)
                .HasComment("Displaying total unit cost of the item\r\nformulation: order_qty * unit_cost")
                .HasColumnName("net_cost");
            entity.Property(e => e.NetCostExclTax)
                .HasPrecision(12, 2)
                .HasColumnName("net_cost_excl_tax");
            entity.Property(e => e.OrderQty)
                .HasPrecision(12, 2)
                .HasComment("Displaying order quantity of the item code, approver can choose to change the item order quantity")
                .HasColumnName("order_qty");
            entity.Property(e => e.OrderUomId)
                .HasComment("System displaying order UOM of each item code from item master setup")
                .HasColumnName("order_uom_id");
            entity.Property(e => e.PoId).HasColumnName("po_id");
            entity.Property(e => e.PurchaseTaxRatePercentage)
                .HasPrecision(5, 2)
                .HasColumnName("purchase_tax_rate_percentage");
            entity.Property(e => e.TotalOrder)
                .HasPrecision(12, 2)
                .HasComment("Formulation: Order UOM * Order quantity")
                .HasColumnName("total_order");
            entity.Property(e => e.UnitCost)
                .HasPrecision(12, 2)
                .HasComment("Displaying unit cost of the item with incl tax or excl tax base on item master.")
                .HasColumnName("unit_cost");
            entity.Property(e => e.UnitCostExclTax)
                .HasPrecision(12, 2)
                .HasColumnName("unit_cost_excl_tax");
            entity.Property(e => e.UomQtyPerCase)
                .HasPrecision(12, 2)
                .HasColumnName("uom_qty_per_case");

            entity.HasOne(d => d.Item).WithMany(p => p.PurchaseOrderDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_order_detail_item_master_fk");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.PurchaseOrderDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_order_detail_item_store_master_fk");

            entity.HasOne(d => d.OrderUom).WithMany(p => p.PurchaseOrderDetails)
                .HasForeignKey(d => d.OrderUomId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_order_detail_uom_master_fk");

            entity.HasOne(d => d.Po).WithMany(p => p.PurchaseOrderDetails)
                .HasForeignKey(d => d.PoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_order_detail_purchase_order_header_fk");
        });

        modelBuilder.Entity<PurchaseOrderHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("purchase_order_header_pk");

            entity.ToTable("purchase_order_header");

            entity.HasIndex(e => e.PurchaseOrderNo, "purchase_order_header_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ApprovedByUserId).HasColumnName("approved_by_user_id");
            entity.Property(e => e.CompanyId)
                .HasComment("Auto Generate from PR")
                .HasColumnName("company_id");
            entity.Property(e => e.ConditionType)
                .HasMaxLength(20)
                .HasComment("CURRENCY, QUANTITY")
                .HasColumnName("condition_type");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CurrencyId)
                .HasComment("Auto Generate from Supplier")
                .HasColumnName("currency_id");
            entity.Property(e => e.DeliveryLocationId).HasColumnName("delivery_location_id");
            entity.Property(e => e.GrandTotal)
                .HasPrecision(12, 2)
                .HasColumnName("grand_total");
            entity.Property(e => e.MinimumBuyingLimit)
                .HasPrecision(12, 2)
                .HasColumnName("minimum_buying_limit");
            entity.Property(e => e.OrderLeadingTime)
                .HasDefaultValue((short)0)
                .HasColumnName("order_leading_time");
            entity.Property(e => e.OrderThreshold)
                .HasPrecision(12, 2)
                .HasColumnName("order_threshold");
            entity.Property(e => e.PoExpiryDate)
                .HasComment("Auto populated from Supplier contract\r\nPO Expiry Date = PO Released Date + Leading time\r\nPO Expiry Date = 15.12.2025 + 6 = 21.12.2025")
                .HasColumnName("po_expiry_date");
            entity.Property(e => e.PurchaseOrderNo)
                .HasMaxLength(30)
                .HasComment("POD+STORECODE+YY+000001")
                .HasColumnName("purchase_order_no");
            entity.Property(e => e.PurchaseRequestNo)
                .HasMaxLength(30)
                .HasComment("Auto Generate from PR")
                .HasColumnName("purchase_request_no");
            entity.Property(e => e.PurchaseTaxRateId).HasColumnName("purchase_tax_rate_id");
            entity.Property(e => e.PurchaseTaxRatePercentage)
                .HasPrecision(5, 2)
                .HasColumnName("purchase_tax_rate_percentage");
            entity.Property(e => e.RefPrId).HasColumnName("ref_pr_id");
            entity.Property(e => e.ReleasedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("released_date");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'HELD'::character varying")
                .HasComment("HELD, REQUEST_FOR_APPROVAL, RELEASED, FIRST_LEVEL_RECEIVED, PARTIAL_DELIVERED, FULL_DELIVERED, REJECTED, CLOSED\r\n•	Held: PO status after PR was submitted\r\n•	Request for approval: PO requested for approval\r\n•	Released: PO has been released\r\n•	First Level Received: PO received first time\r\n•	Partial Delivered: Received partial item in PO\r\n•	Full delivered: Received all item in PO\r\n•	Rejected: PO was rejected by approver\r\n•	Closed: PO got over expiry date")
                .HasColumnName("status");
            entity.Property(e => e.StoreId)
                .HasComment("Auto Generate from PR")
                .HasColumnName("store_id");
            entity.Property(e => e.SubTotal)
                .HasPrecision(12, 2)
                .HasColumnName("sub_total");
            entity.Property(e => e.SubmittedByUserId).HasColumnName("submitted_by_user_id");
            entity.Property(e => e.SubmittedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("submitted_date");
            entity.Property(e => e.SupplierContractId)
                .HasComment("Auto Generate from PR Detail")
                .HasColumnName("supplier_contract_id");
            entity.Property(e => e.SupplierId)
                .HasComment("Auto Generate from PR Detail")
                .HasColumnName("supplier_id");
            entity.Property(e => e.TotalFocQty)
                .HasPrecision(12, 2)
                .HasColumnName("total_foc_qty");
            entity.Property(e => e.TotalFocReceivedQty)
                .HasPrecision(12, 2)
                .HasColumnName("total_foc_received_qty");
            entity.Property(e => e.TotalOrderedQty)
                .HasPrecision(12, 2)
                .HasColumnName("total_ordered_qty");
            entity.Property(e => e.TotalReceivedQty)
                .HasPrecision(12, 2)
                .HasColumnName("total_received_qty");
            entity.Property(e => e.TotalRemainingQty)
                .HasPrecision(12, 2)
                .HasColumnName("total_remaining_qty");
            entity.Property(e => e.TotalTaxAmount)
                .HasPrecision(12, 2)
                .HasColumnName("total_tax_amount");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.ApprovedByUser).WithMany(p => p.PurchaseOrderHeaderApprovedByUsers)
                .HasForeignKey(d => d.ApprovedByUserId)
                .HasConstraintName("purchase_order_header_user_approved_master_fk");

            entity.HasOne(d => d.Company).WithMany(p => p.PurchaseOrderHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_order_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.PurchaseOrderHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("purchase_order_header_created_user_master_fk");

            entity.HasOne(d => d.Currency).WithMany(p => p.PurchaseOrderHeaders)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_order_header_currency_master_fk");

            entity.HasOne(d => d.DeliveryLocation).WithMany(p => p.PurchaseOrderHeaders)
                .HasForeignKey(d => d.DeliveryLocationId)
                .HasConstraintName("purchase_order_header_delivery_location_master_fk");

            entity.HasOne(d => d.PurchaseTaxRate).WithMany(p => p.PurchaseOrderHeaders)
                .HasForeignKey(d => d.PurchaseTaxRateId)
                .HasConstraintName("purchase_order_header_tax_master_fk");

            entity.HasOne(d => d.RefPr).WithMany(p => p.PurchaseOrderHeaders)
                .HasForeignKey(d => d.RefPrId)
                .HasConstraintName("purchase_order_header_purchase_request_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.PurchaseOrderHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_order_header_store_master_fk");

            entity.HasOne(d => d.SubmittedByUser).WithMany(p => p.PurchaseOrderHeaderSubmittedByUsers)
                .HasForeignKey(d => d.SubmittedByUserId)
                .HasConstraintName("purchase_order_header_user_submitted_master_fk");

            entity.HasOne(d => d.SupplierContract).WithMany(p => p.PurchaseOrderHeaders)
                .HasForeignKey(d => d.SupplierContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_order_header_supplier_contract_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.PurchaseOrderHeaders)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_order_header_supplier_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.PurchaseOrderHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("purchase_order_header_updated_user_master_fk");
        });

        modelBuilder.Entity<PurchaseRequestDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("purchase_request_detail_pk");

            entity.ToTable("purchase_request_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.OrderQty)
                .HasPrecision(12, 2)
                .HasColumnName("order_qty");
            entity.Property(e => e.OrderUomId).HasColumnName("order_uom_id");
            entity.Property(e => e.PrId).HasColumnName("pr_id");
            entity.Property(e => e.TotalOrder)
                .HasPrecision(12, 2)
                .HasComment("Formulation: Order UOM * Order quantity")
                .HasColumnName("total_order");
            entity.Property(e => e.UomQtyPerCase)
                .HasPrecision(12, 2)
                .HasColumnName("uom_qty_per_case");

            entity.HasOne(d => d.Item).WithMany(p => p.PurchaseRequestDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_request_detail_item_master_fk");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.PurchaseRequestDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_request_detail_item_store_master_fk");

            entity.HasOne(d => d.OrderUom).WithMany(p => p.PurchaseRequestDetails)
                .HasForeignKey(d => d.OrderUomId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_request_detail_uom_master_fk");

            entity.HasOne(d => d.Pr).WithMany(p => p.PurchaseRequestDetails)
                .HasForeignKey(d => d.PrId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_request_detail_purchase_request_header_fk");
        });

        modelBuilder.Entity<PurchaseRequestHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("purchase_request_header_pk");

            entity.ToTable("purchase_request_header");

            entity.HasIndex(e => e.PurchaseRequestNo, "purchase_request_header_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DeliveryDate).HasColumnName("delivery_date");
            entity.Property(e => e.DeliveryLocationId).HasColumnName("delivery_location_id");
            entity.Property(e => e.PurchaseRequestNo)
                .HasMaxLength(30)
                .HasComment("Formula: PR+STORECODE+YY+000001")
                .HasColumnName("purchase_request_no");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasComment("PENDING, SUBMITTED, APPROVED, REJECTED")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.PurchaseRequestHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_request_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.PurchaseRequestHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("purchase_request_header_user_master_fk");

            entity.HasOne(d => d.DeliveryLocation).WithMany(p => p.PurchaseRequestHeaders)
                .HasForeignKey(d => d.DeliveryLocationId)
                .HasConstraintName("purchase_request_header_delivery_location_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.PurchaseRequestHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_request_header_store_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.PurchaseRequestHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("purchase_request_header_user_updated_master_fk");
        });

        modelBuilder.Entity<ReasonCodeMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("reason_code_pk");

            entity.ToTable("reason_code_master");

            entity.HasIndex(e => e.ReasonCode, "reason_code_master_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('reason_code_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ReasonCode)
                .HasMaxLength(50)
                .HasColumnName("reason_code");
            entity.Property(e => e.ReasonCodeDescription)
                .HasMaxLength(150)
                .HasColumnName("reason_code_description");
            entity.Property(e => e.ReasonGroup)
                .HasMaxLength(50)
                .HasComment("GOODS_RECEIVING, GOODS_RETURN, INVOICE_MATCHING, TRANSFER, ADJUSTMENT, DISPOSAL, IMPLODE_EXPLODE, STOCKTAKE, CUSTOMER RETURN, SALES_COST\r\n\r\nTo select and define the reason group with the following options:\r\n•	Goods Receiving\r\n•	Goods Return\r\n•	Invoice Matching\r\n•	Transfer\r\n•	Adjustment\r\n•	Disposal\r\n•	Implode/Explode\r\n•	Stocktake\r\n•	Customer Return\r\nSales Cost")
                .HasColumnName("reason_group");
            entity.Property(e => e.ReasonType)
                .HasMaxLength(50)
                .HasComment("ADJUSTMENT_BY_QUANTITY_AND_COST, ADJUSTMENT_BY_COST, ADJUSTMENT_BY_QUANTITY\r\nTo input reason type with the following options:\r\n•	Adjustment by Quantity and Cost\r\n•	Adjustment by Cost\r\n•	Adjustment by Quantity")
                .HasColumnName("reason_type");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.ReasonCodeMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("reason_code_master_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.ReasonCodeMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("reason_code_master_user_master_updated_fk");
        });

        modelBuilder.Entity<RebateCodeMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("rebate_code_master_pk");

            entity.ToTable("rebate_code_master");

            entity.HasIndex(e => e.RebateCode, "rebate_code_master_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.GlCode)
                .HasMaxLength(50)
                .HasComment("SAP rebate GL amount for interface (e.g., '40002005').")
                .HasColumnName("gl_code");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasComment("'Active' or 'Inactive'.")
                .HasColumnName("is_active");
            entity.Property(e => e.IsReallocateToStore)
                .HasComment("Option to indicate if the rebate should be reallocated to the store. Options include \"Yes\" or \"No.\"")
                .HasColumnName("is_reallocate_to_store");
            entity.Property(e => e.RebateCode)
                .HasMaxLength(10)
                .HasComment("Mandatory Rebate Code.")
                .HasColumnName("rebate_code");
            entity.Property(e => e.RebateDescription)
                .HasMaxLength(150)
                .HasComment("Rebate code description in English (e.g., 'Listing Fee').")
                .HasColumnName("rebate_description");
            entity.Property(e => e.TaxId).HasColumnName("tax_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.RebateCodeMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("rebate_code_master_user_master_fk");

            entity.HasOne(d => d.Tax).WithMany(p => p.RebateCodeMasters)
                .HasForeignKey(d => d.TaxId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("rebate_code_master_tax_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.RebateCodeMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("rebate_code_master_user_master_updated_fk");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.NameEn, "roles_name_en_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.NameEn)
                .HasMaxLength(100)
                .HasColumnName("name_en");
            entity.Property(e => e.NameKh)
                .HasMaxLength(100)
                .HasColumnName("name_kh");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasMany(d => d.Permissions).WithMany(p => p.Roles)
                .UsingEntity<Dictionary<string, object>>(
                    "RolePermission",
                    r => r.HasOne<Permission>().WithMany()
                        .HasForeignKey("PermissionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_role_permissions_permission"),
                    l => l.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_role_permissions_role"),
                    j =>
                    {
                        j.HasKey("RoleId", "PermissionId").HasName("role_permissions_pkey");
                        j.ToTable("role_permissions");
                        j.IndexerProperty<int>("RoleId")
                            .ValueGeneratedOnAdd()
                            .HasColumnName("role_id");
                        j.IndexerProperty<int>("PermissionId")
                            .ValueGeneratedOnAdd()
                            .HasColumnName("permission_id");
                    });
        });

        modelBuilder.Entity<SaleOrderDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sale_order_detail_pk");

            entity.ToTable("sale_order_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchNumber)
                .HasMaxLength(50)
                .HasColumnName("batch_number");
            entity.Property(e => e.CancelledQty)
                .HasPrecision(18, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("cancelled_qty");
            entity.Property(e => e.DeliveredQty)
                .HasPrecision(18, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("delivered_qty");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.Margin)
                .HasPrecision(5, 2)
                .HasColumnName("margin");
            entity.Property(e => e.Qty)
                .HasPrecision(12, 2)
                .HasColumnName("qty");
            entity.Property(e => e.RetailTaxId).HasColumnName("retail_tax_id");
            entity.Property(e => e.RetailTaxRatePercentage)
                .HasPrecision(5, 2)
                .HasColumnName("retail_tax_rate_percentage");
            entity.Property(e => e.SaleOrderId).HasColumnName("sale_order_id");
            entity.Property(e => e.TaxAmount)
                .HasPrecision(12, 2)
                .HasColumnName("tax_amount");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(12, 2)
                .HasColumnName("total_amount");
            entity.Property(e => e.UnitCost)
                .HasPrecision(12, 2)
                .HasColumnName("unit_cost");
            entity.Property(e => e.UnitPriceExclTax)
                .HasPrecision(18, 4)
                .HasColumnName("unit_price_excl_tax");
            entity.Property(e => e.UnitPriceIncTax)
                .HasPrecision(12, 2)
                .HasColumnName("unit_price_inc_tax");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.SaleOrderDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_detail_item_store_master_fk");

            entity.HasOne(d => d.RetailTax).WithMany(p => p.SaleOrderDetails)
                .HasForeignKey(d => d.RetailTaxId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_detail_tax_master_fk");

            entity.HasOne(d => d.SaleOrder).WithMany(p => p.SaleOrderDetails)
                .HasForeignKey(d => d.SaleOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_detail_sales_order_header_fk");
        });

        modelBuilder.Entity<SaleOrderInvoiceDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sale_order_invoice_detail_pk");

            entity.ToTable("sale_order_invoice_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DeliveryOrderDetailId).HasColumnName("delivery_order_detail_id");
            entity.Property(e => e.InvoiceQty)
                .HasPrecision(18, 2)
                .HasColumnName("invoice_qty");
            entity.Property(e => e.SaleOrderInvoiceId).HasColumnName("sale_order_invoice_id");

            entity.HasOne(d => d.DeliveryOrderDetail).WithMany(p => p.SaleOrderInvoiceDetails)
                .HasForeignKey(d => d.DeliveryOrderDetailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_invoice_detail_delivery_order_detail_fk");

            entity.HasOne(d => d.SaleOrderInvoice).WithMany(p => p.SaleOrderInvoiceDetails)
                .HasForeignKey(d => d.SaleOrderInvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_invoice_detail_sale_order_invoice_header_fk");
        });

        modelBuilder.Entity<SaleOrderInvoiceHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("invoices_pk");

            entity.ToTable("sale_order_invoice_header");

            entity.HasIndex(e => e.InvoiceNumber, "sales_invoice_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('invoices_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DeliveryOrderId).HasColumnName("delivery_order_id");
            entity.Property(e => e.ExchangeRate)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("exchange_rate");
            entity.Property(e => e.InvoiceDate).HasColumnName("invoice_date");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(50)
                .HasComment("System-generated Invoice number.")
                .HasColumnName("invoice_number");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasComment("PENDING, COMPLETED")
                .HasColumnName("status");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_amount");
            entity.Property(e => e.TotalAmountRiel)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_amount_riel");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.SaleOrderInvoiceHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("fk_invoice_created_by");

            entity.HasOne(d => d.DeliveryOrder).WithMany(p => p.SaleOrderInvoiceHeaders)
                .HasForeignKey(d => d.DeliveryOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoices_delivery_order_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.SaleOrderInvoiceHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("fk_invoice_updated_by");
        });

        modelBuilder.Entity<SalesOrderHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sales_order_header_pk");

            entity.ToTable("sales_order_header");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BillingAddress).HasColumnName("billing_address");
            entity.Property(e => e.Channel)
                .HasMaxLength(50)
                .HasDefaultValueSql("'WHOLESALE'::character varying")
                .HasComment("Wholesale")
                .HasColumnName("channel");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.CustomerReference)
                .HasMaxLength(50)
                .HasColumnName("customer_reference");
            entity.Property(e => e.DeliveryDate).HasColumnName("delivery_date");
            entity.Property(e => e.SaleOrderNumber)
                .HasMaxLength(50)
                .HasComment("Format:\r\n\r\n[Prefix “SO” + YYMM + Sequence 6 digits]\r\n\r\nExample: SO-2511-000310")
                .HasColumnName("sale_order_number");
            entity.Property(e => e.SalePersonUserId).HasColumnName("sale_person_user_id");
            entity.Property(e => e.ShippingAddress).HasColumnName("shipping_address");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'DRAFT'::character varying")
                .HasComment("DRAFT, SUBMITTED, APPROVED, REJECTED, CANCELLED, COMPLETED, INCOMPLETE")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(18, 2)
                .HasColumnName("total_amount");
            entity.Property(e => e.TotalCancelledQty)
                .HasPrecision(18, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_cancelled_qty");
            entity.Property(e => e.TotalDeliveredQty)
                .HasPrecision(18, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_delivered_qty");
            entity.Property(e => e.TotalOrderedQty)
                .HasPrecision(18, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_ordered_qty");
            entity.Property(e => e.TotalTaxAmount)
                .HasPrecision(18, 2)
                .HasColumnName("total_tax_amount");
            entity.Property(e => e.TransactionDate)
                .HasComment("To select transaction date.\r\nDate selected must not be a future date.\r\n(Default today)")
                .HasColumnName("transaction_date");
            entity.Property(e => e.Transporter)
                .HasMaxLength(50)
                .HasComment("INTERNAL_TRANSPORTER, EXTERNAL_TRANSPORTER\r\n•	Internal Transporter\r\n•	External Transporter")
                .HasColumnName("transporter");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.SalesOrderHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_order_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.SalesOrderHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("sales_order_header_user_created_master_fk");

            entity.HasOne(d => d.Customer).WithMany(p => p.SalesOrderHeaders)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_order_header_customer_master_fk");

            entity.HasOne(d => d.SalePersonUser).WithMany(p => p.SalesOrderHeaderSalePersonUsers)
                .HasForeignKey(d => d.SalePersonUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_order_header_user_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.SalesOrderHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_order_header_store_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.SalesOrderHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("sales_order_header_user_updated_master_fk");
        });

        modelBuilder.Entity<SalesReceiptDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sales_receipt_detail_pk");

            entity.ToTable("sales_receipt_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchNumber)
                .HasMaxLength(50)
                .HasComment("Batch Number/Expired Date")
                .HasColumnName("batch_number");
            entity.Property(e => e.DiscountAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("Discount given for this item")
                .HasColumnName("discount_amount");
            entity.Property(e => e.ExpiryDate)
                .HasComment("Expiry Date of the item sold")
                .HasColumnName("expiry_date");
            entity.Property(e => e.IsVoid)
                .HasDefaultValue(false)
                .HasColumnName("is_void");
            entity.Property(e => e.ItemBarcode)
                .HasMaxLength(100)
                .HasColumnName("item_barcode");
            entity.Property(e => e.ItemCode)
                .HasMaxLength(50)
                .HasColumnName("item_code");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.Margin)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("Margin = [Net Sales Exc. Tax – Sales Cost]")
                .HasColumnName("margin");
            entity.Property(e => e.MarginPercentage)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("0")
                .HasComment("Margin % = [Margin Amount / Net Sales Exc. Tax] * 100")
                .HasColumnName("margin_percentage");
            entity.Property(e => e.NetSalesExcTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("Net Sales = [Net Sales Inc. Tax – Tax Amount]")
                .HasColumnName("net_sales_exc_tax");
            entity.Property(e => e.NetSalesIncTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("Net Sales Inc. Tax = [Gross Sales – Discount]")
                .HasColumnName("net_sales_inc_tax");
            entity.Property(e => e.PricePerUnit)
                .HasPrecision(12, 2)
                .HasComment("Item price (system price or POS price)")
                .HasColumnName("price_per_unit");
            entity.Property(e => e.RetailTaxCode)
                .HasMaxLength(10)
                .HasColumnName("retail_tax_code");
            entity.Property(e => e.RetailTaxRate)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("retail_tax_rate");
            entity.Property(e => e.SaleAmountExcTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("Sales Amount Exc. Tax")
                .HasColumnName("sale_amount_exc_tax");
            entity.Property(e => e.SaleReceiptId)
                .HasComment("Links line item to receipt")
                .HasColumnName("sale_receipt_id");
            entity.Property(e => e.SalesQty)
                .HasPrecision(12, 2)
                .HasComment("Quantity sold for the item (POS Quantity)")
                .HasColumnName("sales_qty");
            entity.Property(e => e.SystemPrice)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("system_price");
            entity.Property(e => e.TaxAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("Item tax amount")
                .HasColumnName("tax_amount");
            entity.Property(e => e.TotalNetSales)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("Item net price after discount.")
                .HasColumnName("total_net_sales");
            entity.Property(e => e.TotalSales)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("Item net price before discount.")
                .HasColumnName("total_sales");
            entity.Property(e => e.TransactionDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("transaction_date");
            entity.Property(e => e.TransactionType)
                .HasMaxLength(20)
                .HasComment("SLS- Sales inventory will bededucted, RTN- Return inventory will be added.")
                .HasColumnName("transaction_type");

            entity.HasOne(d => d.Item).WithMany(p => p.SalesReceiptDetails)
                .HasForeignKey(d => d.ItemId)
                .HasConstraintName("sales_receipt_detail_item_master_fk");

            entity.HasOne(d => d.SaleReceipt).WithMany(p => p.SalesReceiptDetails)
                .HasForeignKey(d => d.SaleReceiptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_receipt_detail_sales_receipt_header_fk");
        });

        modelBuilder.Entity<SalesReceiptHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sales_receipt_header_pk");

            entity.ToTable("sales_receipt_header");

            entity.HasIndex(e => e.ReceiptNumber, "sales_receipt_header_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CashierUserId)
                .HasMaxLength(100)
                .HasColumnName("cashier_user_id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CustomerMemAccountId).HasColumnName("customer_mem_account_id");
            entity.Property(e => e.ExchangeRate)
                .HasPrecision(12, 2)
                .HasColumnName("exchange_rate");
            entity.Property(e => e.IsDeliveryMartSale)
                .HasDefaultValue(false)
                .HasColumnName("is_delivery_mart_sale");
            entity.Property(e => e.MembershipId).HasColumnName("membership_id");
            entity.Property(e => e.OriginalReceiptNumber)
                .HasMaxLength(100)
                .HasColumnName("original_receipt_number");
            entity.Property(e => e.PosExchangeRateId).HasColumnName("pos_exchange_rate_id");
            entity.Property(e => e.PosNumber)
                .HasMaxLength(50)
                .HasColumnName("pos_number");
            entity.Property(e => e.PostingDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("posting_date");
            entity.Property(e => e.ReceiptNumber)
                .HasMaxLength(50)
                .HasColumnName("receipt_number");
            entity.Property(e => e.RoundingAmount)
                .HasPrecision(12, 2)
                .HasColumnName("rounding_amount");
            entity.Property(e => e.SaleAmountExcTax)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("sale_amount_exc_tax");
            entity.Property(e => e.SalesPersonUserId)
                .HasMaxLength(100)
                .HasColumnName("sales_person_user_id");
            entity.Property(e => e.ShiftId)
                .HasMaxLength(100)
                .HasColumnName("shift_id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.TaxAmount)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("tax_amount");
            entity.Property(e => e.TenderAmount)
                .HasPrecision(12, 2)
                .HasColumnName("tender_amount");
            entity.Property(e => e.TotalDiscount)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_discount");
            entity.Property(e => e.TotalGrossSales)
                .HasPrecision(12, 2)
                .HasColumnName("total_gross_sales");
            entity.Property(e => e.TotalNetSales)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_net_sales");
            entity.Property(e => e.TransactionDateTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("transaction_date_time");
            entity.Property(e => e.TransactionType)
                .HasMaxLength(20)
                .HasComment("'Sales', 'Refund'")
                .HasColumnName("transaction_type");

            entity.HasOne(d => d.Company).WithMany(p => p.SalesReceiptHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_receipt_header_company_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.SalesReceiptHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_receipt_header_store_master_fk");
        });

        modelBuilder.Entity<SalesReceiptPayment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sales_receipt_payments_pk");

            entity.ToTable("sales_receipt_payments");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ApprovalCode)
                .HasMaxLength(50)
                .HasColumnName("approval_code");
            entity.Property(e => e.BankTransferNo)
                .HasMaxLength(50)
                .HasColumnName("bank_transfer_no");
            entity.Property(e => e.ChangeAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("Amount of change returned to the customer when the cash payment exceeds the sales amount.")
                .HasColumnName("change_amount");
            entity.Property(e => e.CouponNumber)
                .HasMaxLength(100)
                .HasColumnName("coupon_number");
            entity.Property(e => e.CreditCardNumber)
                .HasMaxLength(20)
                .HasColumnName("credit_card_number");
            entity.Property(e => e.MerchantCode)
                .HasMaxLength(50)
                .HasColumnName("merchant_code");
            entity.Property(e => e.PaidAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("paid_amount");
            entity.Property(e => e.PaymentMethodId).HasColumnName("payment_method_id");
            entity.Property(e => e.PaymentType)
                .HasMaxLength(50)
                .HasColumnName("payment_type");
            entity.Property(e => e.RoundingAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("Rounding Amount = (Tender Amount - Total Net Sales)")
                .HasColumnName("rounding_amount");
            entity.Property(e => e.TerminalId)
                .HasMaxLength(50)
                .HasComment("POS terminal ID used to scan the credit card.")
                .HasColumnName("terminal_id");
            entity.Property(e => e.VoucherNumber)
                .HasMaxLength(50)
                .HasColumnName("voucher_number");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.SalesReceiptPayments)
                .HasForeignKey(d => d.PaymentMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_receipt_payments_payment_method_master_fk");

            entity.HasOne(d => d.SaleReceipt).WithMany(p => p.SalesReceiptPayments)
                .HasForeignKey(d => d.SaleReceiptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_receipt_payments_sales_receipt_header_fk");
        });

        modelBuilder.Entity<SequenceMaster>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("sequence_master");

            entity.HasIndex(e => new { e.ARefId, e.SeqType }, "uq_sequence_master").IsUnique();

            entity.Property(e => e.ARefId)
                .HasMaxLength(50)
                .HasDefaultValueSql("0")
                .HasColumnName("a_ref_id");
            entity.Property(e => e.LastSeq)
                .HasDefaultValue(0)
                .HasColumnName("last_seq");
            entity.Property(e => e.SeqType)
                .HasMaxLength(50)
                .HasColumnName("seq_type");
        });

        modelBuilder.Entity<SoInvoiceCreditNoteDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sales_credit_note_detail_pk");

            entity.ToTable("so_invoice_credit_note_detail");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('sales_credit_note_detail_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.BatchNumber)
                .HasMaxLength(50)
                .HasColumnName("batch_number");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.Qty)
                .HasPrecision(12, 4)
                .HasComment("Quantity being returned/credited.")
                .HasColumnName("qty");
            entity.Property(e => e.SoInvoiceCnId).HasColumnName("so_invoice_cn_id");
            entity.Property(e => e.TaxAmount)
                .HasPrecision(18, 2)
                .HasColumnName("tax_amount");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(18, 2)
                .HasColumnName("total_amount");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.SoInvoiceCreditNoteDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_credit_note_detail_item_store_master_fk");

            entity.HasOne(d => d.SoInvoiceCn).WithMany(p => p.SoInvoiceCreditNoteDetails)
                .HasForeignKey(d => d.SoInvoiceCnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_credit_note_detail_sales_credit_note_header_fk");
        });

        modelBuilder.Entity<SoInvoiceCreditNoteHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sales_credit_note_header_pk");

            entity.ToTable("so_invoice_credit_note_header");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('sales_credit_note_header_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.BillingAddress).HasColumnName("billing_address");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CreditNoteNumber)
                .HasMaxLength(50)
                .HasColumnName("credit_note_number");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.CustomerReference)
                .HasMaxLength(50)
                .HasColumnName("customer_reference");
            entity.Property(e => e.ExchangeRate)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("exchange_rate");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(50)
                .HasColumnName("invoice_number");
            entity.Property(e => e.OriginalInvoiceId).HasColumnName("original_invoice_id");
            entity.Property(e => e.SalePersonUserId).HasColumnName("sale_person_user_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Draft'::character varying")
                .HasComment("'Draft', 'Submitted', 'Approved'.")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_amount");
            entity.Property(e => e.TotalAmountRiel)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_amount_riel");
            entity.Property(e => e.TotalTaxAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_tax_amount");
            entity.Property(e => e.TransactionDate).HasColumnName("transaction_date");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.SoInvoiceCreditNoteHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_invoice_credit_note_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.SoInvoiceCreditNoteHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("so_invoice_credit_note_header_user_master_fk");

            entity.HasOne(d => d.Customer).WithMany(p => p.SoInvoiceCreditNoteHeaders)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_invoice_credit_note_header_customer_master_fk");

            entity.HasOne(d => d.OriginalInvoice).WithMany(p => p.SoInvoiceCreditNoteHeaders)
                .HasForeignKey(d => d.OriginalInvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_credit_note_header_sales_invoice_fk");

            entity.HasOne(d => d.SalePersonUser).WithMany(p => p.SoInvoiceCreditNoteHeaderSalePersonUsers)
                .HasForeignKey(d => d.SalePersonUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_invoice_credit_note_header_user_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.SoInvoiceCreditNoteHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_invoice_credit_note_header_store_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.SoInvoiceCreditNoteHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("so_invoice_credit_note_header_user_master_fk_1");
        });

        modelBuilder.Entity<SoInvoiceDebitNoteDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("so_invoice_debit_note_detail_pk");

            entity.ToTable("so_invoice_debit_note_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchNumber)
                .HasMaxLength(50)
                .HasColumnName("batch_number");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.Qty)
                .HasPrecision(12, 4)
                .HasColumnName("qty");
            entity.Property(e => e.SoInvoiceCreditNoteDetailId).HasColumnName("so_invoice_credit_note_detail_id");
            entity.Property(e => e.SoInvoiceDebitNoteId).HasColumnName("so_invoice_debit_note_id");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.SoInvoiceDebitNoteDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("so_invoice_debit_note_detail_item_store_map_fk");

            entity.HasOne(d => d.SoInvoiceCreditNoteDetail).WithMany(p => p.SoInvoiceDebitNoteDetails)
                .HasForeignKey(d => d.SoInvoiceCreditNoteDetailId)
                .HasConstraintName("fk_dn_detail_to_cn_detail");

            entity.HasOne(d => d.SoInvoiceDebitNote).WithMany(p => p.SoInvoiceDebitNoteDetails)
                .HasForeignKey(d => d.SoInvoiceDebitNoteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("so_invoice_debit_note_detail_so_invoice_debit_note_header_fk");
        });

        modelBuilder.Entity<SoInvoiceDebitNoteHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sale_order_debit_note_header_pk");

            entity.ToTable("so_invoice_debit_note_header");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('sale_order_debit_note_header_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.BillingAddress).HasColumnName("billing_address");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedById).HasColumnName("created_by_id");
            entity.Property(e => e.CreditNoteNumber)
                .HasMaxLength(50)
                .HasColumnName("credit_note_number");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.CustomerReference)
                .HasMaxLength(50)
                .HasColumnName("customer_reference");
            entity.Property(e => e.DebitNoteNumber)
                .HasMaxLength(50)
                .HasColumnName("debit_note_number");
            entity.Property(e => e.ExchangeRate)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("exchange_rate");
            entity.Property(e => e.SalePersonUserId).HasColumnName("sale_person_user_id");
            entity.Property(e => e.SoInvoiceCreditNoteId).HasColumnName("so_invoice_credit_note_id");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0.0000")
                .HasColumnName("total_amount");
            entity.Property(e => e.TotalAmountRiel)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total_amount_riel");
            entity.Property(e => e.TransactionDate).HasColumnName("transaction_date");

            entity.HasOne(d => d.Company).WithMany(p => p.SoInvoiceDebitNoteHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_debit_note_header_company_master_fk");

            entity.HasOne(d => d.CreatedBy).WithMany(p => p.SoInvoiceDebitNoteHeaderCreatedBies)
                .HasForeignKey(d => d.CreatedById)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_so_invoice_header_created_by");

            entity.HasOne(d => d.Customer).WithMany(p => p.SoInvoiceDebitNoteHeaders)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_debit_note_header_customer_master_fk");

            entity.HasOne(d => d.SalePersonUser).WithMany(p => p.SoInvoiceDebitNoteHeaderSalePersonUsers)
                .HasForeignKey(d => d.SalePersonUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_debit_note_header_user_master_fk");

            entity.HasOne(d => d.SoInvoiceCreditNote).WithMany(p => p.SoInvoiceDebitNoteHeaders)
                .HasForeignKey(d => d.SoInvoiceCreditNoteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_debit_note_header_so_invoice_credit_note_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.SoInvoiceDebitNoteHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_order_debit_note_header_store_master_fk");
        });

        modelBuilder.Entity<StateProvinceMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("states_pk");

            entity.ToTable("state_province_master");

            entity.HasIndex(e => e.StateCode, "state_province_master_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('states_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.StateCode)
                .HasMaxLength(30)
                .HasColumnName("state_code");
            entity.Property(e => e.StateName)
                .HasMaxLength(150)
                .HasColumnName("state_name");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Country).WithMany(p => p.StateProvinceMasters)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("state_province_master_country_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.StateProvinceMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("state_province_master_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.StateProvinceMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("state_province_master_user_master_fk1");
        });

        modelBuilder.Entity<StockTakeAdjustmentAudit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("stock_take_adjustment_audit_pk");

            entity.ToTable("stock_take_adjustment_audit");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .HasComment("NEW, ADJUSTED\r\n\r\n-	New: Every item always display new as it capture from stock take submission.\r\n-	Adjusted: to display adjusted qty from user input during stock take adjustment.")
                .HasColumnName("action");
            entity.Property(e => e.BatchNo)
                .HasMaxLength(30)
                .HasColumnName("batch_no");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CountedQty)
                .HasPrecision(12, 2)
                .HasComment("To display item qty of last action from adjustment. = last adjusted qty – booked value qty.")
                .HasColumnName("counted_qty");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.ItemDivisionId).HasColumnName("item_division_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.StockTakePlanId).HasColumnName("stock_take_plan_id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.StockTakeAdjustmentAudits)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_adjustment_audit_company_master_fk");

            entity.HasOne(d => d.ItemDivision).WithMany(p => p.StockTakeAdjustmentAudits)
                .HasForeignKey(d => d.ItemDivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_adjustment_audit_item_divisions_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.StockTakeAdjustmentAudits)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_adjustment_audit_item_master_fk");

            entity.HasOne(d => d.StockTakePlan).WithMany(p => p.StockTakeAdjustmentAudits)
                .HasForeignKey(d => d.StockTakePlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_adjustment_audit_stock_take_plan_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.StockTakeAdjustmentAudits)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_adjustment_audit_store_master_fk");
        });

        modelBuilder.Entity<StockTakeAdjustmentDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("stock_take_adjustment_detail_pk");

            entity.ToTable("stock_take_adjustment_detail");

            entity.HasIndex(e => new { e.ItemId, e.DivisionId, e.StockTakePlanId }, "stock_take_adjustment_detail_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AdjustmentQty)
                .HasPrecision(12, 2)
                .HasColumnName("adjustment_qty");
            entity.Property(e => e.DivisionId).HasColumnName("division_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.StockTakeAdjustmentId).HasColumnName("stock_take_adjustment_id");
            entity.Property(e => e.StockTakePlanId).HasColumnName("stock_take_plan_id");

            entity.HasOne(d => d.Division).WithMany(p => p.StockTakeAdjustmentDetails)
                .HasForeignKey(d => d.DivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_adjustment_detail_item_divisions_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.StockTakeAdjustmentDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_adjustment_detail_item_master_fk");

            entity.HasOne(d => d.StockTakeAdjustment).WithMany(p => p.StockTakeAdjustmentDetails)
                .HasForeignKey(d => d.StockTakeAdjustmentId)
                .HasConstraintName("stock_take_adjustment_detail_stock_take_adjustment_fk");

            entity.HasOne(d => d.StockTakePlan).WithMany(p => p.StockTakeAdjustmentDetails)
                .HasForeignKey(d => d.StockTakePlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_adjustment_detail_stock_take_plan_header_fk");
        });

        modelBuilder.Entity<StockTakeAdjustmentHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("stock_take_adjustment_pk");

            entity.ToTable("stock_take_adjustment_header");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('stock_take_adjustment_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.StockTakePlanId).HasColumnName("stock_take_plan_id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.StockTakeAdjustmentHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_adjustment_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.StockTakeAdjustmentHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("stock_take_adjustment_user_master_fk");

            entity.HasOne(d => d.StockTakePlan).WithMany(p => p.StockTakeAdjustmentHeaders)
                .HasForeignKey(d => d.StockTakePlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_adjustment_stock_take_plan_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.StockTakeAdjustmentHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_adjustment_store_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.StockTakeAdjustmentHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("stock_take_adjustment_user_updated_master_fk");
        });

        modelBuilder.Entity<StockTakePlanDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("stock_take_plan_detail_pk");

            entity.ToTable("stock_take_plan_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActualCountCost)
                .HasPrecision(12, 2)
                .HasComputedColumnSql("(actual_count_qty * unit_cost)", true)
                .HasColumnName("actual_count_cost");
            entity.Property(e => e.ActualCountQty)
                .HasPrecision(12, 2)
                .HasComment("To display actual count qty / adjustment qty of item.")
                .HasColumnName("actual_count_qty");
            entity.Property(e => e.AdjustmentQty)
                .HasPrecision(12, 2)
                .HasColumnName("adjustment_qty");
            entity.Property(e => e.BookedValueCost)
                .HasPrecision(12, 2)
                .HasComputedColumnSql("(booked_value_qty * unit_cost)", true)
                .HasColumnName("booked_value_cost");
            entity.Property(e => e.BookedValueQty)
                .HasPrecision(12, 2)
                .HasComment("To display booked value qty from freezing stock take.")
                .HasColumnName("booked_value_qty");
            entity.Property(e => e.DivisionId).HasColumnName("division_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ResultStatus)
                .HasMaxLength(50)
                .HasComment("Auto generated •	Loss: Actual Count < Booked Value\r\n•	Gain: Actual Count > Booked Value")
                .HasColumnName("result_status");
            entity.Property(e => e.StockTakePlanId).HasColumnName("stock_take_plan_id");
            entity.Property(e => e.TotalVarianceCost)
                .HasPrecision(12, 2)
                .HasComputedColumnSql("((actual_count_qty - booked_value_qty) * unit_cost)", true)
                .HasColumnName("total_variance_cost");
            entity.Property(e => e.TotalVarianceQty)
                .HasPrecision(12, 2)
                .HasComputedColumnSql("(actual_count_qty - booked_value_qty)", true)
                .HasComment("Auto generated")
                .HasColumnName("total_variance_qty");
            entity.Property(e => e.UnitCost)
                .HasPrecision(12, 2)
                .HasComment("To display unit cost of item. (Average cost).")
                .HasColumnName("unit_cost");

            entity.HasOne(d => d.Division).WithMany(p => p.StockTakePlanDetails)
                .HasForeignKey(d => d.DivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_plan_detail_item_divisions_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.StockTakePlanDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_plan_detail_item_master_fk");

            entity.HasOne(d => d.StockTakePlan).WithMany(p => p.StockTakePlanDetails)
                .HasForeignKey(d => d.StockTakePlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_plan_detail_stock_take_plan_header_fk");
        });

        modelBuilder.Entity<StockTakePlanDivisionMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("stock_take_plan_division_map_pk");

            entity.ToTable("stock_take_plan_division_map");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DivisionId).HasColumnName("division_id");
            entity.Property(e => e.StockTakePlanId).HasColumnName("stock_take_plan_id");

            entity.HasOne(d => d.Division).WithMany(p => p.StockTakePlanDivisionMaps)
                .HasForeignKey(d => d.DivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_plan_division_map_item_divisions_fk");

            entity.HasOne(d => d.StockTakePlan).WithMany(p => p.StockTakePlanDivisionMaps)
                .HasForeignKey(d => d.StockTakePlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_plan_division_map_stock_take_plan_header_fk");
        });

        modelBuilder.Entity<StockTakePlanHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("stock_take_header_pk");

            entity.ToTable("stock_take_plan_header");

            entity.HasIndex(e => e.PlanId, "stock_take_plan_header_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('stock_take_header_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.ConfirmByUserId).HasColumnName("confirm_by_user_id");
            entity.Property(e => e.ConfirmDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("confirm_date");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.ExecutedByUserId).HasColumnName("executed_by_user_id");
            entity.Property(e => e.ExecutionDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("execution_date");
            entity.Property(e => e.FreezingDate).HasColumnName("freezing_date");
            entity.Property(e => e.PlanId)
                .HasMaxLength(30)
                .HasColumnName("plan_id");
            entity.Property(e => e.PlanName)
                .HasMaxLength(300)
                .HasColumnName("plan_name");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasComment("DRAFTED, EXECUTED, CLOSED")
                .HasColumnName("status");
            entity.Property(e => e.StockTakeType)
                .HasMaxLength(20)
                .HasComment("MONTHLY, BI_ANNUAL, ANNUAL\r\n\r\n•	Monthly: To count by month.\r\n•	Bi-Annual: To count by half a year.\r\n•	Annual: To count one time per year.")
                .HasColumnName("stock_take_type");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.TotalVarianceCost)
                .HasPrecision(12, 2)
                .HasColumnName("total_variance_cost");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.StockTakePlanHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_header_company_master_fk");

            entity.HasOne(d => d.ConfirmByUser).WithMany(p => p.StockTakePlanHeaderConfirmByUsers)
                .HasForeignKey(d => d.ConfirmByUserId)
                .HasConstraintName("stock_take_plan_header_user_confirm_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.StockTakePlanHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("stock_take_header_created_user_master_fk");

            entity.HasOne(d => d.ExecutedByUser).WithMany(p => p.StockTakePlanHeaderExecutedByUsers)
                .HasForeignKey(d => d.ExecutedByUserId)
                .HasConstraintName("stock_take_header_execute_user_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.StockTakePlanHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_header_store_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.StockTakePlanHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("stock_take_header_updated_user_master_fk");
        });

        modelBuilder.Entity<StockTakeSubmissionDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("stock_take_submission_detail_pk");

            entity.ToTable("stock_take_submission_detail");

            entity.HasIndex(e => new { e.ItemId, e.StockTakeSubmissionId }, "stock_take_submission_detail_unique").IsUnique();

            entity.HasIndex(e => new { e.StockTakePlanId, e.DivisionId, e.ItemId }, "stock_take_submission_detail_unique_1").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DivisionId).HasColumnName("division_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.Qty)
                .HasPrecision(12, 2)
                .HasColumnName("qty");
            entity.Property(e => e.StockTakePlanId).HasColumnName("stock_take_plan_id");
            entity.Property(e => e.StockTakeSubmissionId).HasColumnName("stock_take_submission_id");

            entity.HasOne(d => d.Division).WithMany(p => p.StockTakeSubmissionDetails)
                .HasForeignKey(d => d.DivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_submission_detail_item_divisions_fk");

            entity.HasOne(d => d.Item).WithMany(p => p.StockTakeSubmissionDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_submission_detail_item_master_fk");

            entity.HasOne(d => d.StockTakePlan).WithMany(p => p.StockTakeSubmissionDetails)
                .HasForeignKey(d => d.StockTakePlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_submission_detail_stock_take_plan_header_fk");

            entity.HasOne(d => d.StockTakeSubmission).WithMany(p => p.StockTakeSubmissionDetails)
                .HasForeignKey(d => d.StockTakeSubmissionId)
                .HasConstraintName("stock_take_submission_detail_stock_take_submission_header_fk");
        });

        modelBuilder.Entity<StockTakeSubmissionHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("stock_take_submission_header_pk");

            entity.ToTable("stock_take_submission_header");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.StockTakePlanId).HasColumnName("stock_take_plan_id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.StockTakeSubmissionHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_submission_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.StockTakeSubmissionHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("stock_take_submission_header_user_master_fk");

            entity.HasOne(d => d.StockTakePlan).WithMany(p => p.StockTakeSubmissionHeaders)
                .HasForeignKey(d => d.StockTakePlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_submission_header_stock_take_plan_header_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.StockTakeSubmissionHeaders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stock_take_submission_header_store_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.StockTakeSubmissionHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("stock_take_submission_header_user_updated_master_fk");
        });

        modelBuilder.Entity<StoreGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("store_groups_pk");

            entity.ToTable("store_groups");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.StoreGroupCode)
                .HasMaxLength(10)
                .HasComment("Allow only 2 digits")
                .HasColumnName("store_group_code");
            entity.Property(e => e.StoreGroupName)
                .HasMaxLength(150)
                .HasColumnName("store_group_name");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.StoreGroupCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("store_groups_created_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.StoreGroupUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("store_groups_updated_user_master_fk_");
        });

        modelBuilder.Entity<StoreMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("stores_pk");

            entity.ToTable("store_master");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('stores_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.DateOpened).HasColumnName("date_opened");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.FinanceSystemCode)
                .HasMaxLength(50)
                .HasColumnName("finance_system_code");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsScanningStore)
                .HasDefaultValue(false)
                .HasColumnName("is_scanning_store");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(50)
                .HasColumnName("phone_number");
            entity.Property(e => e.Postcode)
                .HasMaxLength(20)
                .HasColumnName("postcode");
            entity.Property(e => e.StateProvinceId).HasColumnName("state_province_id");
            entity.Property(e => e.StoreAddressEn)
                .HasMaxLength(300)
                .HasColumnName("store_address_en");
            entity.Property(e => e.StoreAddressKh)
                .HasMaxLength(300)
                .HasColumnName("store_address_kh");
            entity.Property(e => e.StoreCode)
                .HasMaxLength(10)
                .HasComment("auto-generate by system based on store group code “Store Group Code + 3 digits Sequnce”")
                .HasColumnName("store_code");
            entity.Property(e => e.StoreGroupId).HasColumnName("store_group_id");
            entity.Property(e => e.StoreManagerUserId).HasColumnName("store_manager_user_id");
            entity.Property(e => e.StoreNameEn)
                .HasMaxLength(150)
                .HasColumnName("store_name_en");
            entity.Property(e => e.StoreNameKh)
                .HasMaxLength(150)
                .HasColumnName("store_name_kh");
            entity.Property(e => e.StoreShortName)
                .HasMaxLength(50)
                .HasColumnName("store_short_name");
            entity.Property(e => e.StoreType)
                .HasMaxLength(20)
                .HasComment("STORE, WAREHOUSE")
                .HasColumnName("store_type");
            entity.Property(e => e.TaxRegistrationNo)
                .HasMaxLength(50)
                .HasComment("Auto get from company tax_registration_no and can edit.")
                .HasColumnName("tax_registration_no");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.StoreMasters)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stores_companies_fk");

            entity.HasOne(d => d.Country).WithMany(p => p.StoreMasters)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stores_countries_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.StoreMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("store_master_created_user_master_fk");

            entity.HasOne(d => d.StateProvince).WithMany(p => p.StoreMasters)
                .HasForeignKey(d => d.StateProvinceId)
                .HasConstraintName("stores_states_fk");

            entity.HasOne(d => d.StoreGroup).WithMany(p => p.StoreMasters)
                .HasForeignKey(d => d.StoreGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stores_store_groups_fk");

            entity.HasOne(d => d.StoreManagerUser).WithMany(p => p.StoreMasterStoreManagerUsers)
                .HasForeignKey(d => d.StoreManagerUserId)
                .HasConstraintName("store_master_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.StoreMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("store_master_updated_user_master_fk");
        });

        modelBuilder.Entity<SupplierContractMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("supplier_contracts_pk");

            entity.ToTable("supplier_contract_master");

            entity.HasIndex(e => e.ContractCode, "supplier_contract_master_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('supplier_contracts_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.AccountingVendorId)
                .HasMaxLength(20)
                .HasColumnName("accounting_vendor_id");
            entity.Property(e => e.ConditionType)
                .HasMaxLength(20)
                .HasComment("CURRENCY, QUANTITY")
                .HasColumnName("condition_type");
            entity.Property(e => e.ContractCode)
                .HasMaxLength(20)
                .HasComment("Auto-generated by the system after saving the contract master record with the following format:\r\n[Contract Type Prefix + Supplier Code + Sequence 2 digits]\r\ni.	Direct Purchase: [D + Supplier Code + Sequence 2 digits]\r\ne.g., D-10000101\r\nii.	Consignment: [C + Supplier Code + Sequence 2 digits]\r\ne.g., C-10000101")
                .HasColumnName("contract_code");
            entity.Property(e => e.ContractEffectiveEndDate).HasColumnName("contract_effective_end_date");
            entity.Property(e => e.ContractEffectiveStartDate).HasColumnName("contract_effective_start_date");
            entity.Property(e => e.ContractType)
                .HasMaxLength(20)
                .HasComment("DIRECT_PURCHASE,CONSIGNMENT")
                .HasColumnName("contract_type");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CreditTermId).HasColumnName("credit_term_id");
            entity.Property(e => e.FixedMarginPercentage)
                .HasPrecision(12, 2)
                .HasColumnName("fixed_margin_percentage");
            entity.Property(e => e.Friday).HasColumnName("friday");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsDeliveryToWarehouse)
                .HasComment("Yes/No flag that determines whether supplier will deliver items to warehouse.")
                .HasColumnName("is_delivery_to_warehouse");
            entity.Property(e => e.IsPrimaryContract).HasColumnName("is_primary_contract");
            entity.Property(e => e.IsReturnableSupplier)
                .HasComment("Yes/No flag that determines whether supplier contract is returnable.")
                .HasColumnName("is_returnable_supplier");
            entity.Property(e => e.IsTaxSupplier).HasColumnName("is_tax_supplier");
            entity.Property(e => e.MarginCalculationMethod)
                .HasMaxLength(50)
                .HasDefaultValueSql("'FIXED_MARGIN_PERCENTAGE'::character varying")
                .HasComment("FIXED_MARGIN_PERCENTAGE\r\n•	Fixed Margin Percentage")
                .HasColumnName("margin_calculation_method");
            entity.Property(e => e.MinimumBuyingLimit)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("0")
                .HasComment("To input the minimum buying limit value based on condition type:\r\n•	If selects “Currency” type, system expects input in currency (e.g., USD 500 minimum).\r\n•	If selects “Quantity” type, system expects input in units (e.g., 100 pcs minimum)")
                .HasColumnName("minimum_buying_limit");
            entity.Property(e => e.Monday).HasColumnName("monday");
            entity.Property(e => e.OrderLeadingTime)
                .HasComment("Start count from approved PO")
                .HasColumnName("order_leading_time");
            entity.Property(e => e.PurchaseTaxRateId)
                .HasComment("Supplier item purchase cost tax rate with\r\noptions available from tax master (Tax Input type)\r\nThe item cost with tax calculation will be based on this setting. on use for SAP integration not mapping with item")
                .HasColumnName("purchase_tax_rate_id");
            entity.Property(e => e.Saturday).HasColumnName("saturday");
            entity.Property(e => e.Sunday).HasColumnName("sunday");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.TaxRegistrationNo)
                .HasMaxLength(50)
                .HasColumnName("tax_registration_no");
            entity.Property(e => e.Thursday).HasColumnName("thursday");
            entity.Property(e => e.Tuesday).HasColumnName("tuesday");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");
            entity.Property(e => e.Wednesday).HasColumnName("wednesday");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.SupplierContractMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("supplier_contract_master_user_master_fk");

            entity.HasOne(d => d.CreditTerm).WithMany(p => p.SupplierContractMasters)
                .HasForeignKey(d => d.CreditTermId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplier_contract_master_credit_term_master_fk");

            entity.HasOne(d => d.PurchaseTaxRate).WithMany(p => p.SupplierContractMasters)
                .HasForeignKey(d => d.PurchaseTaxRateId)
                .HasConstraintName("supplier_contract_master_tax_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.SupplierContractMasters)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplier_contract_master_supplier_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.SupplierContractMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("supplier_contract_master_user_master_updated_fk");
        });

        modelBuilder.Entity<SupplierMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("suppliers_pkey");

            entity.ToTable("supplier_master");

            entity.HasIndex(e => e.SupplierNameEn, "supplier_master_name_en_unique").IsUnique();

            entity.HasIndex(e => e.SupplierCode, "supplier_master_unique").IsUnique();

            entity.HasIndex(e => e.SupplierNameKh, "supplier_name_kh_master_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('suppliers_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.AddressEn).HasColumnName("address_en");
            entity.Property(e => e.AddressKh).HasColumnName("address_kh");
            entity.Property(e => e.BeneficiaryName)
                .HasMaxLength(50)
                .HasComment("To input the supplier beneficiary name.")
                .HasColumnName("beneficiary_name");
            entity.Property(e => e.ContactPerson)
                .HasMaxLength(50)
                .HasColumnName("contact_person");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CurrencyId).HasColumnName("currency_id");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsAllowEmail)
                .HasDefaultValue(false)
                .HasColumnName("is_allow_email");
            entity.Property(e => e.IsAllowTelegram)
                .HasDefaultValue(false)
                .HasColumnName("is_allow_telegram");
            entity.Property(e => e.IsLandingCostFactor).HasColumnName("is_landing_cost_factor");
            entity.Property(e => e.IsTaxSupplier).HasColumnName("is_tax_supplier");
            entity.Property(e => e.NotificationEmail)
                .HasMaxLength(100)
                .HasColumnName("notification_email");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(50)
                .HasComment("CASH, BANK_TRANSFER, VOUCHER, CREDIT_CARD, SALES_ON_CREDIT, CHEQUE, OTHER\r\n•	Cash\r\n•	Bank Transfer\r\n•	Voucher\r\n•	Credit Card\r\n•	Sales on Credit\r\n•	Cheque\r\n•	Other")
                .HasColumnName("payment_method");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(30)
                .HasColumnName("phone_number");
            entity.Property(e => e.PoSendMethod)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PRINT_ONLY'::character varying")
                .HasComment("PRINT_ONLY, TELEGRAM, EMAIL")
                .HasColumnName("po_send_method");
            entity.Property(e => e.Position)
                .HasMaxLength(50)
                .HasColumnName("position");
            entity.Property(e => e.Postcode)
                .HasMaxLength(50)
                .HasColumnName("postcode");
            entity.Property(e => e.PrimaryContractId).HasColumnName("primary_contract_id");
            entity.Property(e => e.StateProvinceId).HasColumnName("state_province_id");
            entity.Property(e => e.SupplierBankAccountNo)
                .HasMaxLength(50)
                .HasComment("To input the supplier’s bank number")
                .HasColumnName("supplier_bank_account_no");
            entity.Property(e => e.SupplierBankBranchCode)
                .HasMaxLength(50)
                .HasComment("To input the supplier’s bank branch code.")
                .HasColumnName("supplier_bank_branch_code");
            entity.Property(e => e.SupplierBankCode)
                .HasMaxLength(50)
                .HasColumnName("supplier_bank_code");
            entity.Property(e => e.SupplierBankSwiftCode)
                .HasMaxLength(50)
                .HasComment("To input the supplier’s bank SWIFT code.")
                .HasColumnName("supplier_bank_swift_code");
            entity.Property(e => e.SupplierCode)
                .HasMaxLength(10)
                .HasColumnName("supplier_code");
            entity.Property(e => e.SupplierNameEn)
                .HasMaxLength(150)
                .HasColumnName("supplier_name_en");
            entity.Property(e => e.SupplierNameKh)
                .HasMaxLength(150)
                .HasColumnName("supplier_name_kh");
            entity.Property(e => e.SupplierSource)
                .HasMaxLength(20)
                .HasComment("LOCAL, INDENT\r\n\r\nLOCAL =  Direct Purchase")
                .HasColumnName("supplier_source");
            entity.Property(e => e.SupplierType)
                .HasMaxLength(20)
                .HasComment("TRADE,NON_TRADE")
                .HasColumnName("supplier_type");
            entity.Property(e => e.TaxRegistrationNo)
                .HasMaxLength(50)
                .HasColumnName("tax_registration_no");
            entity.Property(e => e.TelegramPhoneNumber)
                .HasMaxLength(50)
                .HasColumnName("telegram_phone_number");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Country).WithMany(p => p.SupplierMasters)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplier_master_country_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.SupplierMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("supplier_master_user_master_fk");

            entity.HasOne(d => d.Currency).WithMany(p => p.SupplierMasters)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplier_master_currency_master_fk");

            entity.HasOne(d => d.PrimaryContract).WithMany(p => p.SupplierMasters)
                .HasForeignKey(d => d.PrimaryContractId)
                .HasConstraintName("supplier_master_supplier_contract_master_fk");

            entity.HasOne(d => d.StateProvince).WithMany(p => p.SupplierMasters)
                .HasForeignKey(d => d.StateProvinceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplier_master_state_province_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.SupplierMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("supplier_master_user_master_fk_1");
        });

        modelBuilder.Entity<SupplierRebate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("supplier_rebate_transaction_pk");

            entity.ToTable("supplier_rebates");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('supplier_rebate_transaction_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.ConfirmedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("confirmed_at");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CreationMethod)
                .HasMaxLength(10)
                .HasDefaultValueSql("'UPLOAD'::character varying")
                .HasComment("UPLOAD or 'Auto' (Future).")
                .HasColumnName("creation_method");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.DivisionId)
                .HasComment("Item hierarchy/Division (e.g., '1', 'PHARMACY').")
                .HasColumnName("division_id");
            entity.Property(e => e.ImportLogId).HasColumnName("import_log_id");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(50)
                .HasColumnName("invoice_number");
            entity.Property(e => e.NetPurchaseAmount)
                .HasPrecision(12, 4)
                .HasDefaultValueSql("0")
                .HasComment("Net purchase amount eligible for the manual rebate input (for reference only).")
                .HasColumnName("net_purchase_amount");
            entity.Property(e => e.PeriodType)
                .HasMaxLength(1)
                .HasComment("'Y' for Yearly, 'M' for Monthly.")
                .HasColumnName("period_type");
            entity.Property(e => e.RebateAmountWithoutTax)
                .HasPrecision(12, 4)
                .HasComment("Rebate amount calculated without tax (can be positive for invoice or negative for credit note).")
                .HasColumnName("rebate_amount_without_tax");
            entity.Property(e => e.RebateCodeId).HasColumnName("rebate_code_id");
            entity.Property(e => e.RebatePeriod)
                .HasMaxLength(7)
                .HasComment("Define the rebate period (e.g., '2025002', '2023001').")
                .HasColumnName("rebate_period");
            entity.Property(e => e.RefInvoiceNumber)
                .HasMaxLength(50)
                .HasComment("Reference Invoice Number (mandatory if rebate amount is minus, for Credit Note).")
                .HasColumnName("ref_invoice_number");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'PENDING'::character varying")
                .HasComment("PENDING, UPDATED, DELETED")
                .HasColumnType("character varying")
                .HasColumnName("status");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.SupplierContractId).HasColumnName("supplier_contract_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.SupplierRebates)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplier_rebate_transaction_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.SupplierRebateCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("supplier_rebates_user_master_fk");

            entity.HasOne(d => d.Customer).WithMany(p => p.SupplierRebates)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplier_rebates_customer_master_fk");

            entity.HasOne(d => d.Division).WithMany(p => p.SupplierRebates)
                .HasForeignKey(d => d.DivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplier_rebates_item_divisions_fk");

            entity.HasOne(d => d.ImportLog).WithMany(p => p.SupplierRebates)
                .HasForeignKey(d => d.ImportLogId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplier_rebates_import_logs_fk");

            entity.HasOne(d => d.RebateCode).WithMany(p => p.SupplierRebates)
                .HasForeignKey(d => d.RebateCodeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplier_rebate_transaction_rebate_code_master_fk");

            entity.HasOne(d => d.Store).WithMany(p => p.SupplierRebates)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplier_rebate_transaction_store_master_fk");

            entity.HasOne(d => d.SupplierContract).WithMany(p => p.SupplierRebates)
                .HasForeignKey(d => d.SupplierContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplier_rebate_transaction_supplier_contract_master_fk");

            entity.HasOne(d => d.Supplier).WithMany(p => p.SupplierRebates)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplier_rebate_transaction_supplier_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.SupplierRebateUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("supplier_rebates_user_master2_fk");
        });

        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("system_settings_pk");

            entity.ToTable("system_settings");

            entity.Property(e => e.Id)
                .HasColumnType("character varying")
                .HasColumnName("id");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .HasComment("EMAIL, TELEGRAM, NOTIFICATION")
                .HasColumnName("category");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Key)
                .HasMaxLength(200)
                .HasColumnName("key");
            entity.Property(e => e.TemplateId).HasColumnName("template_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");
            entity.Property(e => e.Value).HasColumnName("value");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.SystemSettingCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("system_settings_user_master_fk");

            entity.HasOne(d => d.Template).WithMany(p => p.SystemSettings)
                .HasForeignKey(d => d.TemplateId)
                .HasConstraintName("system_settings_templates_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.SystemSettingUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("system_settings_user_master_updated_fk");
        });

        modelBuilder.Entity<TaxMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tax_code_master_pk");

            entity.ToTable("tax_master");

            entity.HasIndex(e => e.TaxCode, "tax_code_master_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('tax_code_master_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsUsed)
                .HasDefaultValue(false)
                .HasColumnName("is_used");
            entity.Property(e => e.TaxCode)
                .HasMaxLength(10)
                .HasColumnName("tax_code");
            entity.Property(e => e.TaxDescription)
                .HasMaxLength(300)
                .HasColumnName("tax_description");
            entity.Property(e => e.TaxRatePercentage)
                .HasPrecision(5, 2)
                .HasComment("Percentage only if input 10, the system will record as 10%")
                .HasColumnName("tax_rate_percentage");
            entity.Property(e => e.TaxType)
                .HasMaxLength(20)
                .HasComment("INPUT_TAX, OUTPUT_TAX")
                .HasColumnName("tax_type");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.TaxMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("tax_code_master_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.TaxMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("tax_code_master_user_master_fk_1");
        });

        modelBuilder.Entity<Template>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("templates_pk");

            entity.ToTable("templates");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.Subject)
                .HasMaxLength(150)
                .HasColumnName("subject");
            entity.Property(e => e.TemplateName)
                .HasMaxLength(150)
                .HasColumnName("template_name");
            entity.Property(e => e.TemplateType)
                .HasMaxLength(50)
                .HasColumnName("template_type");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.TemplateCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("templates_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.TemplateUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("templates_user_master_updated_fk");
        });

        modelBuilder.Entity<TransferDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("transfer_detail_pkey");

            entity.ToTable("transfer_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchNo).HasColumnName("batch_no");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.Qty).HasColumnName("qty");
            entity.Property(e => e.TransferId).HasColumnName("transfer_id");

            entity.HasOne(d => d.Item).WithMany(p => p.TransferDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_detail_item_id_fkey");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.TransferDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_detail_item_store_id_fkey");

            entity.HasOne(d => d.Transfer).WithMany(p => p.TransferDetails)
                .HasForeignKey(d => d.TransferId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_detail_transfer_id_fkey");
        });

        modelBuilder.Entity<TransferHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("transfer_header_pkey");

            entity.ToTable("transfer_header");

            entity.HasIndex(e => e.TransferNumber, "transfer_header_transfer_number_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.DivisionId).HasColumnName("division_id");
            entity.Property(e => e.FromStoreId).HasColumnName("from_store_id");
            entity.Property(e => e.ReasonCodeId).HasColumnName("reason_code_id");
            entity.Property(e => e.Remark).HasColumnName("remark");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.ToStoreId).HasColumnName("to_store_id");
            entity.Property(e => e.TransferNumber).HasColumnName("transfer_number");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");
            entity.Property(e => e.VerifiedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("verified_at");
            entity.Property(e => e.VerifiedByUserId).HasColumnName("verified_by_user_id");

            entity.HasOne(d => d.Company).WithMany(p => p.TransferHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_header_company_id_fkey");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.TransferHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("transfer_header_created_by_user_id_fkey");

            entity.HasOne(d => d.Division).WithMany(p => p.TransferHeaders)
                .HasForeignKey(d => d.DivisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_header_division_id_fkey");

            entity.HasOne(d => d.FromStore).WithMany(p => p.TransferHeaderFromStores)
                .HasForeignKey(d => d.FromStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_header_from_store_id_fkey");

            entity.HasOne(d => d.ReasonCode).WithMany(p => p.TransferHeaders)
                .HasForeignKey(d => d.ReasonCodeId)
                .HasConstraintName("transfer_header_reason_code_master_fk");

            entity.HasOne(d => d.ToStore).WithMany(p => p.TransferHeaderToStores)
                .HasForeignKey(d => d.ToStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_header_to_store_id_fkey");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.TransferHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("transfer_header_updated_by_user_id_fkey");

            entity.HasOne(d => d.VerifiedByUser).WithMany(p => p.TransferHeaderVerifiedByUsers)
                .HasForeignKey(d => d.VerifiedByUserId)
                .HasConstraintName("transfer_header_user_master_fk");
        });

        modelBuilder.Entity<TransferVarianceDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("transfer_variance_detail_pkey");

            entity.ToTable("transfer_variance_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.ToReceiverStoreQty)
                .HasPrecision(12, 2)
                .HasColumnName("to_receiver_store_qty");
            entity.Property(e => e.ToTransferStoreQty)
                .HasPrecision(12, 2)
                .HasColumnName("to_transfer_store_qty");
            entity.Property(e => e.TransferDetailId).HasColumnName("transfer_detail_id");
            entity.Property(e => e.TransferVarianceId).HasColumnName("transfer_variance_id");
            entity.Property(e => e.VarianceQty)
                .HasPrecision(12, 2)
                .HasColumnName("variance_qty");

            entity.HasOne(d => d.Item).WithMany(p => p.TransferVarianceDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_variance_detail_item_id_fkey");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.TransferVarianceDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_variance_detail_item_store_id_fkey");

            entity.HasOne(d => d.TransferDetail).WithMany(p => p.TransferVarianceDetails)
                .HasForeignKey(d => d.TransferDetailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_variance_detail_transfer_detail_id_fkey");

            entity.HasOne(d => d.TransferVariance).WithMany(p => p.TransferVarianceDetails)
                .HasForeignKey(d => d.TransferVarianceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_variance_detail_transfer_variance_id_fkey");
        });

        modelBuilder.Entity<TransferVarianceHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("transfer_variance_header_pkey");

            entity.ToTable("transfer_variance_header");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TransferId).HasColumnName("transfer_id");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.TransferVarianceHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("transfer_variance_header_created_by_user_id_fkey");

            entity.HasOne(d => d.Transfer).WithMany(p => p.TransferVarianceHeaders)
                .HasForeignKey(d => d.TransferId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_variance_header_transfer_id_fkey");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.TransferVarianceHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("transfer_variance_header_updated_by_user_id_fkey");
        });

        modelBuilder.Entity<TransferVerifyInDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("transfer_verify_in_detail_pkey");

            entity.ToTable("transfer_verify_in_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ItemStoreId).HasColumnName("item_store_id");
            entity.Property(e => e.ReceivedQty)
                .HasPrecision(12, 2)
                .HasColumnName("received_qty");
            entity.Property(e => e.TransferDetailId).HasColumnName("transfer_detail_id");
            entity.Property(e => e.TransferVerifyInId).HasColumnName("transfer_verify_in_id");

            entity.HasOne(d => d.Item).WithMany(p => p.TransferVerifyInDetails)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_verify_in_detail_item_id_fkey");

            entity.HasOne(d => d.ItemStore).WithMany(p => p.TransferVerifyInDetails)
                .HasForeignKey(d => d.ItemStoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_verify_in_detail_item_store_id_fkey");

            entity.HasOne(d => d.TransferDetail).WithMany(p => p.TransferVerifyInDetails)
                .HasForeignKey(d => d.TransferDetailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_verify_in_detail_transfer_detail_id_fkey");

            entity.HasOne(d => d.TransferVerifyIn).WithMany(p => p.TransferVerifyInDetails)
                .HasForeignKey(d => d.TransferVerifyInId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_verify_in_detail_transfer_verify_in_id_fkey");
        });

        modelBuilder.Entity<TransferVerifyInHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("transfer_verify_in_header_pkey");

            entity.ToTable("transfer_verify_in_header");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'DRAFTED'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TransferId).HasColumnName("transfer_id");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");
            entity.Property(e => e.VerifiedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("verified_at");
            entity.Property(e => e.VerifiedByUserId).HasColumnName("verified_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.TransferVerifyInHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("transfer_verify_in_header_created_by_user_id_fkey");

            entity.HasOne(d => d.Transfer).WithMany(p => p.TransferVerifyInHeaders)
                .HasForeignKey(d => d.TransferId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfer_verify_in_header_transfer_id_fkey");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.TransferVerifyInHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("transfer_verify_in_header_updated_by_user_id_fkey");

            entity.HasOne(d => d.VerifiedByUser).WithMany(p => p.TransferVerifyInHeaderVerifiedByUsers)
                .HasForeignKey(d => d.VerifiedByUserId)
                .HasConstraintName("transfer_verify_in_header_verified_by_user_id_fkey");
        });

        modelBuilder.Entity<Translate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("translate_pk");

            entity.ToTable("translate");

            entity.HasIndex(e => e.Description, "translate_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(250)
                .HasColumnName("description");
            entity.Property(e => e.NameEn)
                .HasMaxLength(250)
                .HasColumnName("name_en");
            entity.Property(e => e.NameKh)
                .HasMaxLength(250)
                .HasColumnName("name_kh");
        });

        modelBuilder.Entity<UomMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("uoms_pk");

            entity.ToTable("uom_master");

            entity.HasIndex(e => e.UomCode, "uom_master_unique").IsUnique();

            entity.HasIndex(e => e.UomDescription, "uom_master_unique_des").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('uoms_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsUsed)
                .HasDefaultValue(false)
                .HasColumnName("is_used");
            entity.Property(e => e.QtyPerCase)
                .HasPrecision(12, 2)
                .HasColumnName("qty_per_case");
            entity.Property(e => e.UomCode)
                .HasMaxLength(10)
                .HasColumnName("uom_code");
            entity.Property(e => e.UomDescription)
                .HasMaxLength(150)
                .HasColumnName("uom_description");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.UomMasterCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("uom_master_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.UomMasterUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("uom_master_user_master_fk_1");
        });

        modelBuilder.Entity<UserDeviceLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_device_logs_pkey");

            entity.ToTable("user_device_logs");

            entity.HasIndex(e => new { e.IpAddress, e.LoginTime }, "idx_user_device_logs_ip_time").IsDescending(false, true);

            entity.HasIndex(e => e.UserId, "idx_user_device_logs_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BrowserName)
                .HasMaxLength(100)
                .HasColumnName("browser_name");
            entity.Property(e => e.BrowserVersion)
                .HasMaxLength(50)
                .HasColumnName("browser_version");
            entity.Property(e => e.DeviceBrand)
                .HasMaxLength(100)
                .HasColumnName("device_brand");
            entity.Property(e => e.DeviceModel)
                .HasMaxLength(150)
                .HasColumnName("device_model");
            entity.Property(e => e.DeviceType)
                .HasMaxLength(50)
                .HasColumnName("device_type");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(50)
                .HasColumnName("ip_address");
            entity.Property(e => e.IsSuccess)
                .HasDefaultValue(true)
                .HasColumnName("is_success");
            entity.Property(e => e.LocationCity)
                .HasMaxLength(100)
                .HasColumnName("location_city");
            entity.Property(e => e.LocationCountry)
                .HasMaxLength(100)
                .HasColumnName("location_country");
            entity.Property(e => e.LoginTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("login_time");
            entity.Property(e => e.LogoutTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("logout_time");
            entity.Property(e => e.OsName)
                .HasMaxLength(100)
                .HasColumnName("os_name");
            entity.Property(e => e.OsVersion)
                .HasMaxLength(50)
                .HasColumnName("os_version");
            entity.Property(e => e.UserAgent).HasColumnName("user_agent");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserDeviceLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_device_logs_user_master_fk");
        });

        modelBuilder.Entity<UserMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("user_master");

            entity.HasIndex(e => e.EmployeeId, "users_userids_unique").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('users_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(50)
                .HasColumnName("employee_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsAllowEmail)
                .HasDefaultValue(false)
                .HasColumnName("is_allow_email");
            entity.Property(e => e.IsAllowNotification)
                .HasDefaultValue(false)
                .HasColumnName("is_allow_notification");
            entity.Property(e => e.IsAllowTelegram)
                .HasDefaultValue(false)
                .HasColumnName("is_allow_telegram");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("password");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(50)
                .HasColumnName("phone_number");
            entity.Property(e => e.Position)
                .HasMaxLength(100)
                .HasColumnName("position");
            entity.Property(e => e.SignatureId).HasColumnName("signature_id");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");
            entity.Property(e => e.UserType)
                .HasMaxLength(20)
                .HasComment("System,Identity")
                .HasColumnName("user_type");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .HasColumnName("username");

            entity.HasOne(d => d.Signature).WithMany(p => p.UserMasters)
                .HasForeignKey(d => d.SignatureId)
                .HasConstraintName("fk_user_master_signature");

            entity.HasMany(d => d.Permissions).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserPermission",
                    r => r.HasOne<Permission>().WithMany()
                        .HasForeignKey("PermissionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_user_devices_permission"),
                    l => l.HasOne<UserMaster>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_user_devices_user"),
                    j =>
                    {
                        j.HasKey("UserId", "PermissionId").HasName("user_permissions_pkey");
                        j.ToTable("user_permissions");
                        j.IndexerProperty<int>("UserId")
                            .ValueGeneratedOnAdd()
                            .HasColumnName("user_id");
                        j.IndexerProperty<int>("PermissionId")
                            .ValueGeneratedOnAdd()
                            .HasColumnName("permission_id");
                    });

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserRole",
                    r => r.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_user_roles_role"),
                    l => l.HasOne<UserMaster>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_user_roles_user"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId").HasName("user_role_pkey1");
                        j.ToTable("user_roles");
                        j.IndexerProperty<int>("UserId")
                            .HasDefaultValueSql("nextval('user_role_user_id_seq'::regclass)")
                            .HasColumnName("user_id");
                        j.IndexerProperty<int>("RoleId")
                            .HasDefaultValueSql("nextval('user_role_role_id_seq'::regclass)")
                            .HasColumnName("role_id");
                    });
        });

        modelBuilder.Entity<VoucherDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("voucher_detail_pk");

            entity.ToTable("voucher_detail");

            entity.HasIndex(e => e.TransactionId, "voucher_detail_transaction_id_idx");

            entity.HasIndex(e => e.VoucherNumber, "voucher_detail_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateUsed)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("date_used");
            entity.Property(e => e.TransactionId)
                .HasMaxLength(100)
                .HasColumnName("transaction_id");
            entity.Property(e => e.UsageStatus)
                .HasMaxLength(10)
                .HasDefaultValueSql("'ISSUED'::character varying")
                .HasComment("'ISSUED', 'USED', 'EXPIRED'.")
                .HasColumnName("usage_status");
            entity.Property(e => e.VoucherId).HasColumnName("voucher_id");
            entity.Property(e => e.VoucherNumber)
                .HasMaxLength(100)
                .HasComment("UNIQUE. The unique code used by the customer.")
                .HasColumnName("voucher_number");

            entity.HasOne(d => d.Voucher).WithMany(p => p.VoucherDetails)
                .HasForeignKey(d => d.VoucherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("voucher_detail_voucher_header_fk");
        });

        modelBuilder.Entity<VoucherHeader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("voucher_header_pk");

            entity.ToTable("voucher_header");

            entity.HasIndex(e => e.VoucherName, "voucher_header_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.EndDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("end_date");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasComment("'Active' or 'Inactive'.")
                .HasColumnName("is_active");
            entity.Property(e => e.StartDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValueSql("'ISSUED'::character varying")
                .HasComment("'ISSUED', 'USED', 'EXPIRED'.")
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("updated_by_user_id");
            entity.Property(e => e.VoucherId)
                .HasMaxLength(30)
                .HasComment("Auto generate")
                .HasColumnName("voucher_id");
            entity.Property(e => e.VoucherName)
                .HasMaxLength(250)
                .HasColumnName("voucher_name");
            entity.Property(e => e.VoucherValue)
                .HasPrecision(12, 2)
                .HasComment("Voucher discount value. dollar only no percentage allow")
                .HasColumnName("voucher_value");

            entity.HasOne(d => d.Company).WithMany(p => p.VoucherHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("voucher_header_company_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.VoucherHeaderCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("voucher_header_user_master_fk");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.VoucherHeaderUpdatedByUsers)
                .HasForeignKey(d => d.UpdatedByUserId)
                .HasConstraintName("voucher_header_user_updated_master_fk");
        });

        modelBuilder.Entity<VoucherStoreMap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("voucher_store_map_pk");

            entity.ToTable("voucher_store_map");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.VoucherId).HasColumnName("voucher_id");

            entity.HasOne(d => d.Store).WithMany(p => p.VoucherStoreMaps)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("voucher_store_map_store_master_fk");

            entity.HasOne(d => d.Voucher).WithMany(p => p.VoucherStoreMaps)
                .HasForeignKey(d => d.VoucherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("voucher_store_map_voucher_header_fk");
        });

        modelBuilder.Entity<WorkflowInstance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("workflow_instance_pkey");

            entity.ToTable("workflow_instance");

            entity.HasIndex(e => e.ReferenceId, "workflow_instance_reference_id_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CurrentStep).HasColumnName("current_step");
            entity.Property(e => e.ModuleCode).HasColumnName("module_code");
            entity.Property(e => e.ReferenceId).HasColumnName("reference_id");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.WorkflowInstances)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("workflow_instance_user_master_fk");
        });

        modelBuilder.Entity<WorkflowPending>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("workflow_pending_pkey");

            entity.ToTable("workflow_pending");

            entity.HasIndex(e => new { e.WorkflowInstanceId, e.StepId, e.RoleId }, "ux_workflow_pending_active")
                .IsUnique()
                .HasFilter("(is_completed = false)");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompletedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("completed_at");
            entity.Property(e => e.CompletedByUserId).HasColumnName("completed_by_user_id");
            entity.Property(e => e.CompletedRemark).HasColumnName("completed_remark");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsCompleted)
                .HasDefaultValue(false)
                .HasColumnName("is_completed");
            entity.Property(e => e.Remark).HasColumnName("remark");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.StepId).HasColumnName("step_id");
            entity.Property(e => e.WorkflowInstanceId).HasColumnName("workflow_instance_id");

            entity.HasOne(d => d.CompletedByUser).WithMany(p => p.WorkflowPendingCompletedByUsers)
                .HasForeignKey(d => d.CompletedByUserId)
                .HasConstraintName("workflow_pending_user_completed_by_master_fk");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.WorkflowPendingCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("workflow_pending_user_master_fk");

            entity.HasOne(d => d.Step).WithMany(p => p.WorkflowPendings)
                .HasForeignKey(d => d.StepId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("workflow_pending_step_id_fkey");

            entity.HasOne(d => d.WorkflowInstance).WithMany(p => p.WorkflowPendings)
                .HasForeignKey(d => d.WorkflowInstanceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("workflow_pending_workflow_instance_id_fkey");
        });

        modelBuilder.Entity<WorkflowStatusHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("workflow_status_history_pk");

            entity.ToTable("workflow_status_history");

            entity.HasIndex(e => new { e.EntityType, e.EntityId }, "idx_workflow_entity");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Action)
                .HasMaxLength(30)
                .HasComment("'SUBMIT', 'APPROVE', 'REJECT'")
                .HasColumnName("action");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.EntityType)
                .HasMaxLength(50)
                .HasComment("'PURCHASE_REQUEST', 'PURCHASE_ORDER', 'COST_CHANGE', 'GOOD_RECEIVED', 'INVOICE_MATCHING', 'GOOD_RETURNS', 'PRICE_CHANGE', 'IMPLODE_EXPLODE', 'LANDING_COST_ALLOCATION'")
                .HasColumnName("entity_type");
            entity.Property(e => e.Remark).HasColumnName("remark");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasColumnName("status");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.WorkflowStatusHistories)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("workflow_status_history_user_master_fk");
        });

        modelBuilder.Entity<WorkflowStep>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("workflow_step_pkey");

            entity.ToTable("workflow_step");

            entity.HasIndex(e => new { e.ModuleCode, e.StepOrder }, "uq_workflow_step").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsFinal)
                .HasDefaultValue(false)
                .HasColumnName("is_final");
            entity.Property(e => e.ModuleCode)
                .HasComment("PURCHASE_REQUEST, PURCHASE_ORDER, SALE_ORDER, GOODS_RETURN")
                .HasColumnName("module_code");
            entity.Property(e => e.StepOrder).HasColumnName("step_order");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.WorkflowSteps)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("workflow_step_user_master_fk");
        });

        modelBuilder.Entity<WorkflowStepRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("workflow_step_role_pk");

            entity.ToTable("workflow_step_role");

            entity.HasIndex(e => new { e.WorkflowStepId, e.RoleId }, "workflow_step_role_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId)
                .HasComment("Auto-populated from the JWT sub claim during API transaction.")
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.WorkflowStepId).HasColumnName("workflow_step_id");

            entity.HasOne(d => d.Role).WithMany(p => p.WorkflowStepRoles)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("workflow_step_role_roles_fk");

            entity.HasOne(d => d.WorkflowStep).WithMany(p => p.WorkflowStepRoles)
                .HasForeignKey(d => d.WorkflowStepId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("workflow_step_role_workflow_step_fk");
        });
        modelBuilder.HasSequence("brand_code_seq");
        modelBuilder.HasSequence("cost_change_code_seq");
        modelBuilder.HasSequence("cost_change_seq");
        modelBuilder.HasSequence("coupon_seq");
        modelBuilder.HasSequence("customer_code_seq");
        modelBuilder.HasSequence("disposal_number_seq");
        modelBuilder.HasSequence("document_no_lcf_seq");
        modelBuilder.HasSequence("document_number_seq");
        modelBuilder.HasSequence("gr_number_seq");
        modelBuilder.HasSequence("invoice_matching_number_seq");
        modelBuilder.HasSequence("item_code_seq");
        modelBuilder.HasSequence("item_group_seq");
        modelBuilder.HasSequence("lcf_code_seq");
        modelBuilder.HasSequence("location_code_seq");
        modelBuilder.HasSequence("mix_match_seq");
        modelBuilder.HasSequence("price_change_seq");
        modelBuilder.HasSequence("return_number_seq");
        modelBuilder.HasSequence("special_price_rule_code_seq");
        modelBuilder.HasSequence("supplier_code_seq");
        modelBuilder.HasSequence("total_bill_offer_seq");
        modelBuilder.HasSequence("transfer_number_seq");
        modelBuilder.HasSequence("uom_code_seq");
        modelBuilder.HasSequence("voucher_seq");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
