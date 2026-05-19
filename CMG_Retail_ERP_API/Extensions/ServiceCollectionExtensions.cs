using CMG_Retail_ERP_Service.Repositories;
using CMG_Retail_ERP_Service.Repositories.User;
using CMG_Retail_ERP_Service.Repositories.Role;

using CMG_Retail_ERP_Service.Repositories.PermissionGroup;
using CMG_Retail_ERP_Service.Repositories.Permission;
using CMG_Retail_ERP_Service.Repositories.DeviceToken;
using CMG_Retail_ERP_Service.Repositories.UserDevice;
using CMG_Retail_ERP_Service.Repositories.UserPermission;
using CMG_Retail_ERP_Service.Repositories.UserRole;
using CMG_Retail_ERP_Service.Repositories.Authentication;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;


using CMG_Retail_ERP_Service.Repositories.RolePermission;
using CMG_Retail_ERP_Service.Repositories.Notification;

using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Repositories.ItemDivision;
using CMG_Retail_ERP_Service.Repositories.ItemDepartment;
using CMG_Retail_ERP_Service.Repositories.ItemSubCategory;
using CMG_Retail_ERP_Service.Repositories.ItemSegment;
using CMG_Retail_ERP_Service.Repositories.Brand;
using CMG_Retail_ERP_Service.Repositories.Company;
using CMG_Retail_ERP_Service.Repositories.Country;
using CMG_Retail_ERP_Service.Repositories.Currency;
using CMG_Retail_ERP_Service.Repositories.UOM;
using CMG_Retail_ERP_Service.Repositories.Tax;
using CMG_Retail_ERP_Service.Repositories.PaymentMethod;
using CMG_Retail_ERP_Service.Repositories.StateProvince;
using CMG_Retail_ERP_Service.Repositories.AuditLog;
using CMG_Retail_ERP_Service.Repositories.CreditTerm;
using CMG_Retail_ERP_Service.Repositories.Customer;
using CMG_Retail_ERP_Service.Repositories.ExchangeRateMaster;
using CMG_Retail_ERP_Service.Repositories.InvoiceFormMaster;
using CMG_Retail_ERP_Service.Repositories.ItemMaster;
using CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster;
using CMG_Retail_ERP_Service.Repositories.RebateCodeMaster;
using CMG_Retail_ERP_Service.Repositories.Store;
using CMG_Retail_ERP_Service.Repositories.StoreGroup;
using CMG_Retail_ERP_Service.Repositories.Supplier;
using CMG_Retail_ERP_Service.Repositories.SupplierContract;
using CMG_Retail_ERP_Service.Repositories.LandingCosFactor;
using CMG_Retail_ERP_Service.Repositories.MembershipAccount;
using CMG_Retail_ERP_Service.Repositories.MembershipMaster;
using CMG_Retail_ERP_Service.Repositories.MembershipTier;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest;
using CMG_Retail_ERP_Service.Repositories.PurchaseOrder;
using CMG_Retail_ERP_Service.Repositories.CostChange;
using CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice;
using CMG_Retail_ERP_Service.Repositories.WorkflowStep;
using CMG_Retail_ERP_Service.Repositories.ImplodeExplode;
using CMG_Retail_ERP_Service.Repositories.GoodReceiving;
using CMG_Retail_ERP_Service.Repositories.LandingCostAllocation;
using CMG_Retail_ERP_Service.Repositories.InvoiceMatching;
using CMG_Retail_ERP_Service.Repositories.DeliveryLocation;
using CMG_Retail_ERP_Service.Repositories.DeliveryOrder;
using CMG_Retail_ERP_Service.Repositories.GoodReturn;
using CMG_Retail_ERP_Service.Repositories.GoodReturnCollection;
using CMG_Retail_ERP_Service.Repositories.SaleOrder;
using CMG_Retail_ERP_Service.Repositories.PromotionGroup;
using CMG_Retail_ERP_Service.Repositories.CreditNoteMatching;
using CMG_Retail_ERP_Service.Repositories.Sales;
using CMG_Retail_ERP_Service.Repositories.SaleCreditNote;
using CMG_Retail_ERP_Service.Services.Permission;
using CMG_Retail_ERP_Service.Helpers.ExcelHelper.cs;
using CMG_Retail_ERP_Service.Repositories.Disposal;
using CMG_Retail_ERP_Service.Repositories.Report.InventoryReport;
using CMG_Retail_ERP_Service.Repositories.InventoryAdjustment;
using CMG_Retail_ERP_Service.Repositories.StockTakePlan;
using CMG_Retail_ERP_Service.Repositories.StockTakeSubmission;
using CMG_Retail_ERP_Service.Repositories.StockTakeAdjustment;
using CMG_Retail_ERP_Service.Repositories.StockAvailability;
using CMG_Retail_ERP_Service.Repositories.PriceChange;
using CMG_Retail_ERP_Service.Repositories.ItemGroup;
using CMG_Retail_ERP_Service.Repositories.MixMatchPromotion;
using CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill;
using CMG_Retail_ERP_Service.Repositories.Voucher;
using CMG_Retail_ERP_Service.Repositories.Coupon;
using CMG_Retail_ERP_Service.Repositories.Rebate;
using CMG_Retail_ERP_Service.Repositories.RebateUpload;
using CMG_Retail_ERP_Service.Repositories.StoreTransferVariance;
using CMG_Retail_ERP_Service.Repositories.StoreTransferVerifyIn;
using CMG_Retail_ERP_Service.Repositories.Transfer;
using CMG_Retail_ERP_Service.Repositories.SaleDebitNote;
using CMG_Retail_ERP_Service.Repositories.SaleReport;


namespace CMG_Retail_ERP_API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();

            services.AddScoped<IPermissionGroupRepository, PermissionGroupRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IDeviceTokenRepository, DeviceTokenRepository>();
            services.AddScoped<IUserDeviceRepository, UserDeviceRepository>();
            services.AddScoped<IUserPermissionRepository, UserPermissionRepository>();

            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            services.AddScoped<IAuthRepository, AuthRepository>();


            services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();

            services.AddScoped<IFileLocationRepository, FileLocationRepository>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            //services.AddScoped<ITranslateRepository, TranslateRepository>();

            services.AddScoped<IItemDivisionRepository, ItemDivisionRepository>();
            services.AddScoped<IImportLogRepository, ImportLogRepository>();

            //services.AddTransient<FirebaseNotificationService>();

            services.AddScoped<ISignalRService, SignalRService>();
            services.AddScoped<IItemDepartmentRepository, ItemDepartmentRepository>();
            services.AddScoped<IItemCategoryRepository, ItemCategoryRepository>();
            services.AddScoped<IItemSubCategoryRepository, ItemSubCategoryRepository>();
            services.AddScoped<IItemSegmentRepository, ItemSegmentRepository>();
            services.AddScoped<IBrandRepository, BrandRepository>();
            services.AddScoped<IUOMRepository, UOMRepository>();
            services.AddScoped<ITaxRepository, TaxRepository>();
            services.AddScoped<IPaymentMethodRepository, PaymentMethodRepository>();
            services.AddScoped<ICompanyRepository, CompanyRepository>();
            services.AddScoped<ICountryRepository, CountryRepository>();
            services.AddScoped<ICurrencyRepository, CurrencyRepository>();
            services.AddScoped<IStateProvinceRepository, StateProvinceRepository>();
            services.AddScoped<IStoreGroupRepository, StoreGroupRepository>();
            services.AddScoped<IStoreRepository, StoreRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();

            services.AddScoped<IAuditLogRepository, AuditLogRepository>();
            services.AddScoped<ICreditTermRepository, CreditTermRepository>();
            services.AddScoped<IItemMasterRepository, ItemMasterRepository>();
            services.AddScoped<IExchangeRateMasterRepository, ExchangeRateMasterRepository>();
            services.AddScoped<IInvoiceFormMasterRepository, InvoiceFormMasterRepository>();
            services.AddScoped<IReasonCodeMasterRepository, ReasonCodeMasterRepository>();
            services.AddScoped<IRebateCodeMasterRepository, RebateCodeMasterRepository>();
            services.AddScoped<IRebateUploadRepository, RebateUploadRepository>();
            services.AddScoped<IRebateRepository, RebateRepository>();

            services.AddScoped<ISupplierRepository, SupplierRepository>();
            services.AddScoped<ISupplierContractRepository, SupplierContractRepository>();

            services.AddScoped<ILandingCosFactorRepository, LandingCosFactorRepository>();
            services.AddScoped<IMembershipMasterRepository, MembershipMasterRepository>();
            services.AddScoped<IMembershipTierRepository, MembershipTierRepository>();
            services.AddScoped<IMembershipAccountRepository, MembershipAccountRepository>();

            services.AddScoped<IPurchaseRequestRepository, PurchaseRequestRepository>();
            services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
            services.AddScoped<ICostChangeRepository, CostChangeRepository>();
            services.AddScoped<IWorkflowStepRepository, WorkflowStepRepository>();
            services.AddScoped<IImplodeExplodeRepository, ImplodeExplodeRepository>();

            services.AddScoped<IGoodReceivingRepository, GoodReceivingRepository>();
            services.AddScoped<ILandingCostAllocationRepository, LandingCostAllocationRepository>();
            services.AddScoped<IInvoiceMatchingRepository, InvoiceMatchingRepository>();
            services.AddScoped<IDeliveryLocationRepository, DeliveryLocationRepository>();
            services.AddScoped<ICustomerSpecialPriceRepository, CustomerSpecialPriceRepository>();

            services.AddScoped<IGoodReturnRepository, GoodReturnRepository>();
            services.AddScoped<IGoodReturnCollectionRepository, GoodReturnCollectionRepository>();
            services.AddScoped<ISalesOrderRepository, SalesOrderRepository>();
            services.AddScoped<IPromotionGroupRepository, PromotionGroupRepository>();
            services.AddScoped<ICreditNoteMatchingRepository, CreditNoteMatchingRepository>();
            services.AddScoped<IDeliveryOrderRepository, DeliveryOrderRepository>();
            services.AddScoped<ISalesRepository, SalesRepository>();
            services.AddScoped<ISaleCreditNoteRepository, SaleCreditNoteRepository>();
            services.AddScoped<ISaleDebitNoteRepository, SaleDebitNoteRepository>();
            services.AddScoped<ISaleOrderReportRepository, SaleOrderReportRepository>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IInventoryReportRepository, InventoryReportRepository>();
            services.AddScoped<IExcelHelper, ExcelHelper>();

            services.AddScoped<IInventoryAdjustmentRepository, InventoryAdjustmentRepository>();
            services.AddScoped<IStockTakePlanRepository, StockTakePlanRepository>();
            services.AddScoped<IDisposalRepository, DisposalRepository>();
            services.AddScoped<IStoreTransferRepository, StoreTransferRepository>();
            services.AddScoped<IStoreTransferVerifyInRepository, StoreTransferVerifyInRepository>();
            services.AddScoped<IStoreTransferVarianceRepository, StoreTransferVarianceRepository>();
            services.AddScoped<IStockTakeSubmissionRepository, StockTakeSubmissionRepository>();
            services.AddScoped<IStockTakeAdjustmentRepository, StockTakeAdjustmentRepository>();
            services.AddScoped<IStockAvailabilityRepository, StockAvailabilityRepository>();
            services.AddScoped<IPriceChangeRepository, PriceChangeRepository>();
            services.AddScoped<IItemGroupRepository, ItemGroupRepository>();
            services.AddScoped<IMixMatchPromotionRepository, MixMatchPromotionRepository>();
            services.AddScoped<IMixMatchTotalBillRepository, MixMatchTotalBillRepository>();
            services.AddScoped<IVoucherRepository, VoucherRepository>();
            services.AddScoped<ICouponRepository, CouponRepository>();


            services.AddSingleton<IUriRepository>(o =>
            {
                var accessor = o.GetRequiredService<IHttpContextAccessor>();
                var request = accessor.HttpContext?.Request;

                string baseUri;

                if (request != null)
                {
                    baseUri = $"{request.Scheme}://{request.Host.Value}";
                }
                else
                {
                    // Fallback for HostedService, Queue Worker, warm-up calls
                    baseUri = "http://localhost";
                }

                return new UriRepository(baseUri);
            });


            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new HeaderApiVersionReader("X-API-Version");
            });

            // Add Swagger for API documentation
            services.AddEndpointsApiExplorer();


            return services;
        }
    }
}
