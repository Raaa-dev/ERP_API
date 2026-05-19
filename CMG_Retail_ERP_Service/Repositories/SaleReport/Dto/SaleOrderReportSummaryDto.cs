using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.SaleReport.Dto
{
    public class SaleOrderReportSummaryDto
    {
        public string? Store { get; set; }
        public DateOnly? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateOnly? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public string? DocumentType { get; set; }
        public string? DocumentNumber { get; set; }
        public string? ChannelType { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? AccountNumber { get; set; }
        public string? Customer { get; set; }
        public string? CustomerGroup { get; set; }
        public string? Currency { get; set; }
        public decimal? TotalGrossSale { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? TotalNetSale { get; set; }
        public string? Transporter { get; set; }
        public string? Status { get; set; }
        public int? SalePerson { get; set; }
        public string? SalePersonName { get; set; }
        public string? BillAddress { get; set; }
        public string? ShippingTo { get; set; }
    }
}
