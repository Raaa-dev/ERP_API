using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeliveryLocationMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto
{
    public class PurchaseRequestReadDto
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }

        public int StoreId { get; set; }

        /// <summary>
        /// Formula: PR+STORECODE+YY+000001
        /// </summary>
        public string PurchaseRequestNo { get; set; } = null!;

        public DateOnly? DeliveryDate { get; set; }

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
        /// PENDING, SUBMITTED, APPROVED
        /// </summary>
        public string Status { get; set; } = null!;

        public int? DeliveryLocationId { get; set; }

        public DateTime? ApprovedDate { get; set; }


        public PurchaseRequestCompanyReadDto? Company { get; set; }

        public PurchaseRequestStoreReadDto? Store { get; set; }

        public DeliveryLocationReadDto? DeliveryLocation { get; set; }


        public UserReadDto? CreatedByUser { get; set; }

        public UserReadDto? UpdatedByUser { get; set; }

        public bool? IsCanApprove { get; set; }

        public List<PurchaseRequestDetailReadDto>? PurchaseRequestDetails { get; set; }

        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }


    }

    public class PurchaseRequestCompanyReadDto
    {
        public int Id { get; set; }
        public string CompanyCode { get; set; } = null!;
        public string CompanyNameEn { get; set; } = null!;

        public string CompanyNameKh { get; set; } = null!;

        public string CompanyAddressEn { get; set; } = null!;

        public string CompanyAddressKh { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public string Email { get; set; } = null!;

        public bool IsActive { get; set; }

        public string TaxRegistrationNo { get; set; } = null!;

        public string FinanceSystemCode { get; set; } = null!;

        public int CurrencyId { get; set; }

        public int TaxRetailId { get; set; }

        public int TaxCostId { get; set; }


    }

    public class PurchaseRequestStoreReadDto
    {
        public int Id { get; set; }

        public string StoreCode { get; set; } = null!;

        public string StoreNameEn { get; set; } = null!;

        public string StoreNameKh { get; set; } = null!;

        public int StoreGroupId { get; set; }

        public int? StateProvinceId { get; set; }

        public int CountryId { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }

        public bool IsActive { get; set; }

        public int CompanyId { get; set; }

        public string StoreShortName { get; set; } = null!;

        public string FinanceSystemCode { get; set; } = null!;

        public string StoreAddressEn { get; set; } = null!;

        public string StoreAddressKh { get; set; } = null!;


        public string StoreType { get; set; } = null!;

        public string TaxRegistrationNo { get; set; } = null!;

        public DateOnly? DateOpened { get; set; }

        public string Postcode { get; set; } = null!;

        public int? StoreManagerUserId { get; set; }

        public bool IsScanningStore { get; set; }

    }


}
