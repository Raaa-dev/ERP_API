using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;

namespace CMG_Retail_ERP_Service.Repositories.LandingCostAllocation.Dto
{
    public class LandingCostAllocationDetailReadDto
    {
        public int Id { get; set; }

        public int LandingCostAllocationId { get; set; }

        public int SupplierContractId { get; set; }

        public int LandingCostFactorId { get; set; }

        public decimal Amount { get; set; }

        public AllocationLandingCostFactorReadDto LandingCostFactor { get; set; } = null!;

        public SupplierContractReadDto SupplierContract { get; set; } = null!;

        public SupplierReadDto Supplier { get; set; } = null!;

    }

    public class AllocationLandingCostFactorReadDto
    {
        public int Id { get; set; }

        public string LcfCode { get; set; } = null!;

        public string LcfDescription { get; set; } = null!;

        /// <summary>
        /// AIR_FREIGHT, LAND_FREIGHT, SEA_FREIGHT
        /// </summary>
        public string TransportType { get; set; } = null!;

        /// <summary>
        /// SOFT_GOODS, HARD_GOODS
        /// </summary>
        public string GoodsType { get; set; } = null!;

        /// <summary>
        /// FOB,CIF,C_F,EX_FACTORY,CFA,DDU,GENERAL
        /// </summary>
        public string DeliveryTerms { get; set; } = null!;

        public bool IsActive { get; set; }

        public string GlMappingCode { get; set; } = null!;
    }
}
