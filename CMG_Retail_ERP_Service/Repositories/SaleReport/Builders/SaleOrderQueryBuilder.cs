using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.SaleReport.Dto;
using DocumentFormat.OpenXml.VariantTypes;
using Microsoft.EntityFrameworkCore;

namespace CMG_Retail_ERP_Service.Repositories.SaleReport.Builders
{
 
    public class SaleOrderQueryBuilder
      {
        private readonly RetailErpContext _context;
        private SaleOrderReportFilterDto _filter;
        private DateOnly? _fromDate;
        private DateOnly? _toDate;
        public SaleOrderQueryBuilder(RetailErpContext context)
        {
            _context = context;

        }
        public SaleOrderQueryBuilder WithFilter(SaleOrderReportFilterDto filter)
        {
            _filter = filter;
            return this;
        }

        public SaleOrderQueryBuilder WithDateRange(DateOnly? from, DateOnly? to)
        {
            _fromDate = from;
            _toDate = to;
            return this;
        }

        public IQueryable<SaleOrderReportSummaryDto> BuildSaleOrderBySummary()
        {
            return _context.SalesOrderHeaders
              .Where(h =>
                  (!_filter.CompanyId.HasValue || h.CompanyId == _filter.CompanyId) &&
                  (!_filter.StoreIds.Any() || _filter.StoreIds.Contains(h.StoreId)) &&
                  (!_filter.CustomerId.HasValue || h.CustomerId == _filter.CustomerId) &&
                  (!_filter.SalePersonUserId.HasValue || h.SalePersonUserId == _filter.SalePersonUserId) &&
                  (!_fromDate.HasValue || h.TransactionDate >= _fromDate.Value) &&
                  (!_toDate.HasValue || h.TransactionDate <= _toDate.Value) &&
                  (string.IsNullOrEmpty(_filter.Status) || h.Status == _filter.Status)
              ).SelectMany(h => h.SaleOrderDetails.Where(d =>
                    string.IsNullOrEmpty(_filter.ItemCode) || d.ItemStore.Item.ItemCode == _filter.ItemCode
                ), (h, d) => new SaleOrderReportSummaryDto
                {
                  Store = h.Store.StoreCode +"-" + h.Store.StoreNameEn,
                  DocumentType = "Sale Order",
                  DocumentNumber = h.SaleOrderNumber,
                  CreatedDate = h.TransactionDate,
                  CreatedBy = h.CreatedByUser.Username,
                  UpdatedDate = h.UpdatedAt.HasValue ? DateOnly.FromDateTime(h.UpdatedAt.Value) : (DateOnly?)null,
                  UpdatedBy = h.UpdatedByUser.Username,
                  Status = h.Status,
                  ChannelType = "Wholesale",
                  ReferenceNumber = h.CustomerReference,
                  AccountNumber = h.Customer.AccountingCustomerId,
                  Customer = h.Customer.CustomerNameEn,
                  CustomerGroup = h.Customer.CustomerGroup,
                  Currency = h.Customer.Currency.CurrencyCode,                           
                  TotalGrossSale = d.TotalAmount,             
                  TaxAmount = d.TaxAmount,
                  TotalNetSale = d.TotalAmount - d.TaxAmount,
                  Transporter = h.Transporter,
                  SalePerson = h.SalePersonUser.Id,
                  SalePersonName = h.SalePersonUser.Username,
                  BillAddress = h.BillingAddress,
                  ShippingTo = h.ShippingAddress
              });
        }


        public IQueryable<SaleOrderReportSummaryDto> BuildDeliveryOrderBySummary()
        {
            return _context.DeliveryOrderHeaders
              .Where(h =>
                  (!_filter.CompanyId.HasValue || h.CompanyId == _filter.CompanyId) &&
                  (!_filter.StoreIds.Any() || _filter.StoreIds.Contains(h.StoreId)) &&
                  (!_filter.CustomerId.HasValue || h.CustomerId == _filter.CustomerId) &&
                  (!_filter.SalePersonUserId.HasValue || h.SalePersonUserId == _filter.SalePersonUserId) &&
                  (!_fromDate.HasValue || h.TransactionDate >= _fromDate.Value) &&
                  (!_toDate.HasValue || h.TransactionDate <= _toDate.Value) &&
                  (string.IsNullOrEmpty(_filter.Status) || h.Status == _filter.Status)
              ).SelectMany(h => h.DeliveryOrderDetails.Where(d =>
                    string.IsNullOrEmpty(_filter.ItemCode) || d.SoDetail.ItemStore.Item.ItemCode == _filter.ItemCode
                ), (h, d) => new SaleOrderReportSummaryDto
              {
                  Store = h.Store.StoreCode +"-" + h.Store.StoreNameEn,
                  DocumentType = "Delivery Order",
                  DocumentNumber = h.DeliveryOrderNumber,
                  CreatedDate = h.TransactionDate,
                  CreatedBy = h.CreatedByUser.Username,
                  UpdatedDate = h.UpdatedAt.HasValue ? DateOnly.FromDateTime(h.UpdatedAt.Value) : (DateOnly?)null,
                  UpdatedBy = h.UpdatedByUser.Username,
                  Status = h.Status,
                  ChannelType = "Wholesale",
                  ReferenceNumber = h.SaleOrderNumber,
                  AccountNumber = h.Customer.AccountingCustomerId,
                  Customer = h.Customer.CustomerNameEn,
                  CustomerGroup = h.Customer.CustomerGroup,
                  Currency = h.Customer.Currency.CurrencyCode,
                  TotalGrossSale = d.SoDetail.TotalAmount,
                  TaxAmount = d.SoDetail.TaxAmount,
                  TotalNetSale = d.SoDetail.TotalAmount - d.SoDetail.TaxAmount,
                  Transporter = h.Transporter,
                  SalePerson = h.SalePersonUser.Id,
                  SalePersonName = h.SalePersonUser.Username,
                  BillAddress = h.BillingAddress,
                  ShippingTo = h.ShippingAddress
              });
        }


        public IQueryable<SaleOrderReportSummaryDto> BuildInvoiceBySummary()
        {
            return _context.SaleOrderInvoiceHeaders
              .Where(h =>
                  (!_filter.CompanyId.HasValue || h.DeliveryOrder.CompanyId == _filter.CompanyId) &&
                  (!_filter.StoreIds.Any() || _filter.StoreIds.Contains(h.DeliveryOrder.StoreId)) &&
                  (!_filter.CustomerId.HasValue || h.DeliveryOrder.CustomerId == _filter.CustomerId) &&
                  (!_filter.SalePersonUserId.HasValue || h.DeliveryOrder.SalePersonUserId == _filter.SalePersonUserId) &&
                  (!_fromDate.HasValue || h.DeliveryOrder.TransactionDate >= _fromDate.Value) &&
                  (!_toDate.HasValue || h.DeliveryOrder.TransactionDate <= _toDate.Value) &&
                  (string.IsNullOrEmpty(_filter.Status) || h.Status == _filter.Status)
              ).SelectMany(h => h.SaleOrderInvoiceDetails.Where(d =>
                    string.IsNullOrEmpty(_filter.ItemCode) || d.DeliveryOrderDetail.SoDetail.ItemStore.Item.ItemCode == _filter.ItemCode
                ), (h, d) => new SaleOrderReportSummaryDto
              {
                  Store = h.DeliveryOrder.Store.StoreCode+" - "+ h.DeliveryOrder.Store.StoreNameEn,
                  DocumentType = "Sale Order Invoice",
                  DocumentNumber = h.InvoiceNumber,
                  CreatedDate = h.CreatedAt.HasValue ? DateOnly.FromDateTime(h.CreatedAt.Value) : (DateOnly?)null,
                  CreatedBy = h.CreatedByUser.Username,
                  UpdatedDate = h.UpdatedAt.HasValue ? DateOnly.FromDateTime(h.UpdatedAt.Value) : (DateOnly?)null,
                  UpdatedBy = h.UpdatedByUser.Username,
                  Status = h.Status,
                  ChannelType = "Wholesale",
                  ReferenceNumber = h.DeliveryOrder.DeliveryOrderNumber,
                  AccountNumber = h.DeliveryOrder.Customer.AccountingCustomerId,
                  Customer = h.DeliveryOrder.Customer.CustomerNameEn,
                  CustomerGroup = h.DeliveryOrder.Customer.CustomerGroup,
                  Currency = h.DeliveryOrder.Customer.Currency.CurrencyCode,    
                  TaxAmount = d.DeliveryOrderDetail.SoDetail.TaxAmount,
                  TotalNetSale = d.DeliveryOrderDetail.SoDetail.TotalAmount - d.DeliveryOrderDetail.SoDetail.TaxAmount,
                  TotalGrossSale = d.DeliveryOrderDetail.SoDetail.TotalAmount,
                  Transporter = h.DeliveryOrder.Transporter,
                  SalePerson = h.DeliveryOrder.SalePersonUser.Id,
                  SalePersonName = h.DeliveryOrder.SalePersonUser.Username,
                  BillAddress = h.DeliveryOrder.BillingAddress,
                  ShippingTo = h.DeliveryOrder.ShippingAddress
              });
        }


        public IQueryable<SaleOrderReportSummaryDto> BuildCreditNoteBySummary()
        {
            return _context.SoInvoiceCreditNoteHeaders
              .Where(h =>
                  (!_filter.CompanyId.HasValue || h.CompanyId == _filter.CompanyId) &&
                  (!_filter.StoreIds.Any() || _filter.StoreIds.Contains(h.StoreId)) &&
                  (!_filter.CustomerId.HasValue || h.CustomerId == _filter.CustomerId) &&
                  (!_filter.SalePersonUserId.HasValue || h.SalePersonUserId == _filter.SalePersonUserId) &&
                  (!_fromDate.HasValue || h.TransactionDate >= _fromDate.Value) &&
                  (!_toDate.HasValue || h.TransactionDate <= _toDate.Value) &&
                  (string.IsNullOrEmpty(_filter.Status) || h.Status == _filter.Status)
              ).SelectMany(h => h.SoInvoiceCreditNoteDetails.Where(d =>
                    string.IsNullOrEmpty(_filter.ItemCode) || d.ItemStore.Item.ItemCode == _filter.ItemCode
                ), (h, d) => new SaleOrderReportSummaryDto
              {
                  Store = d.ItemStore.Store.StoreCode + " - " + d.ItemStore.Store.StoreNameEn,
                  DocumentType = "Sale Credit Note",
                  DocumentNumber = h.CreditNoteNumber,
                  CreatedDate = h.TransactionDate,
                  CreatedBy = h.CreatedByUser.Username,
                  UpdatedDate = h.UpdatedAt.HasValue ? DateOnly.FromDateTime(h.UpdatedAt.Value) : (DateOnly?)null,
                  UpdatedBy = h.UpdatedByUser.Username,
                  Status = h.Status,
                  ChannelType = "Wholesale",
                  ReferenceNumber = h.InvoiceNumber,
                  AccountNumber = h.Customer.AccountingCustomerId,
                  Customer = h.Customer.CustomerNameEn,
                  CustomerGroup = h.Customer.CustomerGroup,
                  Currency = h.Customer.Currency.CurrencyCode,
                  TotalGrossSale = d.TotalAmount,
                  TaxAmount = d.TaxAmount,
                  TotalNetSale = d.TotalAmount - d.TaxAmount,
                  Transporter = h.OriginalInvoice.DeliveryOrder.Transporter,
                  SalePerson = h.SalePersonUser.Id,
                  SalePersonName = h.SalePersonUser.Username,
                  BillAddress = h.BillingAddress,
                  ShippingTo = h.OriginalInvoice.DeliveryOrder.ShippingAddress
              });
        }


        public IQueryable<SaleOrderReportSummaryDto> BuildDebitNoteBySummary()
        {
            return _context.SoInvoiceDebitNoteHeaders
              .Where(h =>
                  (!_filter.CompanyId.HasValue || h.CompanyId == _filter.CompanyId) &&
                  (!_filter.StoreIds.Any() || _filter.StoreIds.Contains(h.StoreId)) &&
                  (!_filter.CustomerId.HasValue || h.CustomerId == _filter.CustomerId) &&
                  (!_filter.SalePersonUserId.HasValue || h.SalePersonUserId == _filter.SalePersonUserId) &&
                  (!_fromDate.HasValue || h.TransactionDate >= _fromDate.Value) &&
                  (!_toDate.HasValue || h.TransactionDate <= _toDate.Value) &&
                  (string.IsNullOrEmpty(_filter.Status) || h.Status == _filter.Status)
              ).SelectMany(h => h.SoInvoiceDebitNoteDetails.Where(d =>
                    string.IsNullOrEmpty(_filter.ItemCode) || d.ItemStore.Item.ItemCode == _filter.ItemCode
                ), (h, d) => new SaleOrderReportSummaryDto
                {
                    Store = d.ItemStore.Store.StoreCode + " - " + d.ItemStore.Store.StoreNameEn,
                    DocumentType = "Sale Debit Note",
                    DocumentNumber = h.DebitNoteNumber,
                    CreatedDate = h.TransactionDate,
                    CreatedBy = h.CreatedBy.Username,
                    //UpdatedDate = h.UpdatedAt.HasValue ? DateOnly.FromDateTime(h.UpdatedAt.Value) : (DateOnly?)null,
                    //UpdatedBy = h.UpdatedByUser.Username,
                    Status = h.Status,                 
                    ChannelType = "Wholesale",
                    ReferenceNumber = h.CreditNoteNumber,
                    AccountNumber = h.Customer.AccountingCustomerId,
                    Customer = h.Customer.CustomerNameEn,
                    CustomerGroup = h.Customer.CustomerGroup,
                    Currency = h.Customer.Currency.CurrencyCode,                 
                    TotalGrossSale = d.SoInvoiceCreditNoteDetail.TotalAmount,
                    TaxAmount = d.SoInvoiceCreditNoteDetail.TaxAmount,
                    TotalNetSale = d.SoInvoiceCreditNoteDetail.TotalAmount - d.SoInvoiceCreditNoteDetail.TaxAmount,              
                    Transporter = h.SoInvoiceCreditNote.OriginalInvoice.DeliveryOrder.Transporter,
                    SalePerson = h.SalePersonUser.Id,
                    SalePersonName = h.SalePersonUser.Username,
                    BillAddress = h.BillingAddress,
                    ShippingTo = h.SoInvoiceCreditNote.OriginalInvoice.DeliveryOrder.ShippingAddress
                });
        }



        // Build Report By Detail

        public IQueryable<SaleOrderReportDetailReadDto> BuildSaleOrderByDetail()
        {
            return _context.SalesOrderHeaders
              .Where(h =>
                  (!_filter.CompanyId.HasValue || h.CompanyId == _filter.CompanyId) &&
                  (!_filter.StoreIds.Any() || _filter.StoreIds.Contains(h.StoreId)) &&
                  (!_filter.CustomerId.HasValue || h.CustomerId == _filter.CustomerId) &&
                  (!_filter.SalePersonUserId.HasValue || h.SalePersonUserId == _filter.SalePersonUserId) &&
                  (!_fromDate.HasValue || h.TransactionDate >= _fromDate.Value) &&
                  (!_toDate.HasValue || h.TransactionDate <= _toDate.Value) &&
                  (string.IsNullOrEmpty(_filter.Status) || h.Status == _filter.Status)
              ).SelectMany(h => h.SaleOrderDetails.Where(d =>
                    string.IsNullOrEmpty(_filter.ItemCode) || d.ItemStore.Item.ItemCode == _filter.ItemCode
                ),
              (h, d) => new SaleOrderReportDetailReadDto
              {
                  Store = h.Store.StoreCode + " - " + h.Store.StoreNameEn,
                  DocumentType = "Sale Order",
                  DocumentNumber = h.SaleOrderNumber,
                  CreatedDate = h.TransactionDate,
                  CreatedBy = h.CreatedByUser.Username,
                  UpdatedDate = h.UpdatedAt.HasValue ? DateOnly.FromDateTime(h.UpdatedAt.Value) : (DateOnly?)null,
                  UpdatedBy = h.UpdatedByUser.Username,
                  Status = h.Status,
                  ItemCode = d.ItemStore.Item.ItemCode,
                  Description = d.ItemStore.Item.ItemDescriptionEn,
                  Quantity = d.Qty,
                  ChannelType = "Wholesale",
                  ReferenceNumber = h.CustomerReference,
                  AccountNumber = h.Customer.AccountingCustomerId,
                  Customer = h.Customer.CustomerNameEn,
                  CustomerGroup = h.Customer.CustomerGroup,
                  Currency = h.Customer.Currency.CurrencyCode,
                  Division = d.ItemStore.Item.ItemDivision.DivisionDescription,
                  Department = d.ItemStore.Item.ItemDepartment.DepartmentDescription,
                  Category = d.ItemStore.Item.ItemCategory.CategoryDescription,
                  SubCategory = d.ItemStore.Item.ItemSubCategory.SubCategoryDescription,
                  Segement = d.ItemStore.Item.ItemSegment.SegmentDescription,
                  UomDescription = d.ItemStore.Item.Uom.UomDescription,
                  ItemBatchExpiryDate = d.ExpiryDate.ToString(),
                  UnitCost = d.UnitCost,
                  UnitPrice = d.UnitPriceIncTax - d.TaxAmount,
                  TotalGrossSale = d.TotalAmount,
                  TotalAmount = d.TotalAmount,
                  TaxAmount = d.TaxAmount,
                  TotalNetSale = d.TotalAmount - d.TaxAmount,
                  Margin = d.Margin,
                  MarginPercentage = d.Margin.ToString(),
                  Transporter = h.Transporter,
                  SalePerson = h.SalePersonUser.Id,
                  SalePersonName = h.SalePersonUser.Username,
                  BillAddress = h.BillingAddress,
                  ShippingTo = h.ShippingAddress
              });
        }


        public IQueryable<SaleOrderReportDetailReadDto> BuildDeliveryOrderByDetail()
        {
            return _context.DeliveryOrderHeaders
              .Where(h =>
                  (!_filter.CompanyId.HasValue || h.CompanyId == _filter.CompanyId) &&
                  (!_filter.StoreIds.Any() || _filter.StoreIds.Contains(h.StoreId)) &&
                  (!_filter.CustomerId.HasValue || h.CustomerId == _filter.CustomerId) &&
                  (!_filter.SalePersonUserId.HasValue || h.SalePersonUserId == _filter.SalePersonUserId) &&
                  (!_fromDate.HasValue || h.TransactionDate >= _fromDate.Value) &&
                  (!_toDate.HasValue || h.TransactionDate <= _toDate.Value) &&
                  (string.IsNullOrEmpty(_filter.Status) || h.Status == _filter.Status)
              ).SelectMany(h => h.DeliveryOrderDetails.Where(d =>
                    string.IsNullOrEmpty(_filter.ItemCode) || d.SoDetail.ItemStore.Item.ItemCode == _filter.ItemCode
                ), (h, d) => new SaleOrderReportDetailReadDto
              {
                  Store = h.Store.StoreCode + " - " + h.Store.StoreNameEn,
                  DocumentType = "Delivery Order",
                  DocumentNumber = h.DeliveryOrderNumber,
                  CreatedDate = h.TransactionDate,
                  CreatedBy = h.CreatedByUser.Username,
                  UpdatedDate = h.UpdatedAt.HasValue ? DateOnly.FromDateTime(h.UpdatedAt.Value) : (DateOnly?)null,
                  UpdatedBy = h.UpdatedByUser.Username,
                  Status = h.Status,
                  ItemCode = d.SoDetail.ItemStore.Item.ItemCode,
                  Description = d.SoDetail.ItemStore.Item.ItemDescriptionEn,
                  Quantity = d.Qty,
                  ChannelType = "Wholesale",
                  ReferenceNumber = h.SaleOrderNumber,
                  AccountNumber = h.Customer.AccountingCustomerId,
                  Customer = h.Customer.CustomerNameEn,
                  CustomerGroup = h.Customer.CustomerGroup,
                  Currency = h.Customer.Currency.CurrencyCode,
                  Division = d.SoDetail.ItemStore.Item.ItemDivision.DivisionDescription,
                  Department = d.SoDetail.ItemStore.Item.ItemDepartment.DepartmentDescription,
                  Category = d.SoDetail.ItemStore.Item.ItemCategory.CategoryDescription,
                  SubCategory = d.SoDetail.ItemStore.Item.ItemSubCategory.SubCategoryDescription,
                  Segement = d.SoDetail.ItemStore.Item.ItemSegment.SegmentDescription,
                  UomDescription = d.SoDetail.ItemStore.Item.Uom.UomDescription,
                  ItemBatchExpiryDate = d.ExpiryDate.ToString(),
                  UnitCost = d.SoDetail.UnitCost,
                  UnitPrice = d.SoDetail.UnitPriceIncTax - d.SoDetail.TaxAmount,
                  TotalGrossSale =d.SoDetail.TotalAmount,
                  TotalAmount = d.SoDetail.TotalAmount,
                  TaxAmount = d.SoDetail.TaxAmount,
                  TotalNetSale = d.SoDetail.TotalAmount - d.SoDetail.TaxAmount,
                  Margin = d.SoDetail.Margin,
                  MarginPercentage = d.SoDetail.Margin.ToString(),
                  Transporter = h.Transporter,
                  SalePerson = h.SalePersonUser.Id,
                  SalePersonName = h.SalePersonUser.Username,
                  BillAddress = h.BillingAddress,
                  ShippingTo = h.ShippingAddress
              });
        }


        public IQueryable<SaleOrderReportDetailReadDto> BuildInvoiceByDetail()
        {
            return _context.SaleOrderInvoiceHeaders
              .Where(h =>
                  (!_filter.CompanyId.HasValue || h.DeliveryOrder.CompanyId == _filter.CompanyId) &&
                  (!_filter.StoreIds.Any() || _filter.StoreIds.Contains(h.DeliveryOrder.StoreId)) &&
                  (!_filter.CustomerId.HasValue || h.DeliveryOrder.CustomerId == _filter.CustomerId) &&
                  (!_filter.SalePersonUserId.HasValue || h.DeliveryOrder.SalePersonUserId == _filter.SalePersonUserId) &&
                  (!_fromDate.HasValue || h.DeliveryOrder.TransactionDate >= _fromDate.Value) &&
                  (!_toDate.HasValue || h.DeliveryOrder.TransactionDate <= _toDate.Value) &&
                  (string.IsNullOrEmpty(_filter.Status) || h.Status == _filter.Status)
              ).SelectMany(h => h.SaleOrderInvoiceDetails.Where(d =>
                    string.IsNullOrEmpty(_filter.ItemCode) || d.DeliveryOrderDetail.SoDetail.ItemStore.Item.ItemCode == _filter.ItemCode
                ), (h, d) => new SaleOrderReportDetailReadDto
              {
                  Store = h.DeliveryOrder.Store.StoreCode + " - " + h.DeliveryOrder.Store.StoreNameEn,
                  DocumentType = "Sale Order Invoice",
                  DocumentNumber = h.InvoiceNumber,
                  CreatedDate = h.CreatedAt.HasValue ? DateOnly.FromDateTime(h.CreatedAt.Value) : (DateOnly?)null,
                  CreatedBy = h.CreatedByUser.Username,
                  UpdatedDate = h.UpdatedAt.HasValue ? DateOnly.FromDateTime(h.UpdatedAt.Value) : (DateOnly?)null,
                  UpdatedBy = h.UpdatedByUser.Username,
                  Status = h.Status,
                  ItemCode = d.DeliveryOrderDetail.SoDetail.ItemStore.Item.ItemCode,
                  Description = d.DeliveryOrderDetail.SoDetail.ItemStore.Item.ItemDescriptionEn,
                  Quantity = d.InvoiceQty,
                  ChannelType = "Wholesale",
                  ReferenceNumber = h.DeliveryOrder.DeliveryOrderNumber,
                  AccountNumber = h.DeliveryOrder.Customer.AccountingCustomerId,
                  Customer = h.DeliveryOrder.Customer.CustomerNameEn,
                  CustomerGroup = h.DeliveryOrder.Customer.CustomerGroup,
                  Currency = h.DeliveryOrder.Customer.Currency.CurrencyCode,
                  Division = d.DeliveryOrderDetail.SoDetail.ItemStore.Item.ItemDivision.DivisionDescription,
                  Department = d.DeliveryOrderDetail.SoDetail.ItemStore.Item.ItemDepartment.DepartmentDescription,
                  Category = d.DeliveryOrderDetail.SoDetail.ItemStore.Item.ItemCategory.CategoryDescription,
                  SubCategory = d.DeliveryOrderDetail.SoDetail.ItemStore.Item.ItemSubCategory.SubCategoryDescription,
                  Segement = d.DeliveryOrderDetail.SoDetail.ItemStore.Item.ItemSegment.SegmentDescription,
                  UomDescription = d.DeliveryOrderDetail.SoDetail.ItemStore.Item.Uom.UomDescription,             
                  ItemBatchExpiryDate = d.DeliveryOrderDetail.SoDetail.ExpiryDate.ToString(),
                  UnitCost = d.DeliveryOrderDetail.SoDetail.UnitCost,
                  UnitPrice = d.DeliveryOrderDetail.SoDetail.UnitPriceIncTax - d.DeliveryOrderDetail.SoDetail.TaxAmount,
                  TotalGrossSale = d.DeliveryOrderDetail.SoDetail.TotalAmount,
                  TotalAmount = d.DeliveryOrderDetail.SoDetail.TotalAmount,
                  TaxAmount = d.DeliveryOrderDetail.SoDetail.TaxAmount,
                  TotalNetSale = d.DeliveryOrderDetail.SoDetail.TotalAmount- d.DeliveryOrderDetail.SoDetail.TaxAmount,
                  Margin = d.DeliveryOrderDetail.SoDetail.Margin,
                  MarginPercentage = d.DeliveryOrderDetail.SoDetail.Margin.ToString(),
                  Transporter = h.DeliveryOrder.Transporter,
                  SalePerson = h.DeliveryOrder.SalePersonUser.Id,
                  SalePersonName = h.DeliveryOrder.SalePersonUser.Username,
                  BillAddress = h.DeliveryOrder.BillingAddress,
                  ShippingTo = h.DeliveryOrder.ShippingAddress
              });
        }


        public IQueryable<SaleOrderReportDetailReadDto> BuildCreditNoteByDetail()
        {
            return _context.SoInvoiceCreditNoteHeaders
              .Where(h =>
                  (!_filter.CompanyId.HasValue || h.CompanyId == _filter.CompanyId) &&
                  (!_filter.StoreIds.Any() || _filter.StoreIds.Contains(h.StoreId)) &&
                  (!_filter.CustomerId.HasValue || h.CustomerId == _filter.CustomerId) &&
                  (!_filter.SalePersonUserId.HasValue || h.SalePersonUserId == _filter.SalePersonUserId) &&
                  (!_fromDate.HasValue || h.TransactionDate >= _fromDate.Value) &&
                  (!_toDate.HasValue || h.TransactionDate <= _toDate.Value) &&
                  (string.IsNullOrEmpty(_filter.Status) || h.Status == _filter.Status)
              ).SelectMany(h => h.SoInvoiceCreditNoteDetails.Where(d =>
                    string.IsNullOrEmpty(_filter.ItemCode) || d.ItemStore.Item.ItemCode == _filter.ItemCode
                ), (h, d) => new SaleOrderReportDetailReadDto
              {
                  Store = d.ItemStore.Store.StoreCode + " - " + d.ItemStore.Store.StoreNameEn,
                  DocumentType = "Sale Credit Note",
                  DocumentNumber = h.CreditNoteNumber,
                  CreatedDate = h.TransactionDate,
                  CreatedBy = h.CreatedByUser.Username,
                  UpdatedDate = h.UpdatedAt.HasValue ? DateOnly.FromDateTime(h.UpdatedAt.Value) : (DateOnly?)null,
                  UpdatedBy = h.UpdatedByUser.Username,
                  Status = h.Status,
                  ItemCode = d.ItemStore.Item.ItemCode,
                  Description = d.ItemStore.Item.ItemDescriptionEn,
                  Quantity = d.Qty,
                  ChannelType = "Wholesale",
                  ReferenceNumber = d.SoInvoiceCn.OriginalInvoice.DeliveryOrder.DeliveryOrderNumber,
                  AccountNumber = h.Customer.AccountingCustomerId,
                  Customer = h.Customer.CustomerNameEn,
                  CustomerGroup = h.Customer.CustomerGroup,
                  Currency = h.Customer.Currency.CurrencyCode,
                  Division = d.ItemStore.Item.ItemDivision.DivisionDescription,
                  Department = d.ItemStore.Item.ItemDepartment.DepartmentDescription,
                  Category = d.ItemStore.Item.ItemCategory.CategoryDescription,
                  SubCategory = d.ItemStore.Item.ItemSubCategory.SubCategoryDescription,
                  Segement = d.ItemStore.Item.ItemSegment.SegmentDescription,
                  UomDescription = d.ItemStore.Item.Uom.UomDescription,
                  ItemBatchExpiryDate = d.ExpiryDate.ToString(),
                  UnitCost = d.ItemStore.Item.WholesalePrice.SellPrice,
                  UnitPrice = d.Qty == 0 ? 0 : d.Qty / d.TotalAmount,
                  TotalGrossSale = d.TotalAmount,
                  TotalAmount = d.TotalAmount,
                  TaxAmount = d.TaxAmount,
                  TotalNetSale = d.TotalAmount - d.TaxAmount,
                  Margin = d.TotalAmount - ( d.Qty * d.ItemStore.Item.WholesalePrice.UnitCostExclTax),
                  MarginPercentage = ((d.TotalAmount - d.TaxAmount) == 0? 0:(((d.TotalAmount - d.TaxAmount)
                  - (d.Qty * d.ItemStore.Item.WholesalePrice.UnitCostExclTax))/(d.TotalAmount - d.TaxAmount)
                  ) * 100).ToString(),
                  Transporter = d.SoInvoiceCn.OriginalInvoice.DeliveryOrder.Transporter,
                  SalePerson = h.SalePersonUser.Id,
                  SalePersonName = h.SalePersonUser.Username,
                  BillAddress = h.BillingAddress,
                  ShippingTo = d.SoInvoiceCn.OriginalInvoice.DeliveryOrder.ShippingAddress
                });
        }


        public IQueryable<SaleOrderReportDetailReadDto> BuildDebitNoteByDetail()
        {
            return _context.SoInvoiceDebitNoteHeaders
              .Where(h =>
                  (!_filter.CompanyId.HasValue || h.CompanyId == _filter.CompanyId) &&
                  (!_filter.StoreIds.Any() || _filter.StoreIds.Contains(h.StoreId)) &&
                  (!_filter.CustomerId.HasValue || h.CustomerId == _filter.CustomerId) &&
                  (!_filter.SalePersonUserId.HasValue || h.SalePersonUserId == _filter.SalePersonUserId) &&
                  (!_fromDate.HasValue || h.TransactionDate >= _fromDate.Value) &&
                  (!_toDate.HasValue || h.TransactionDate <= _toDate.Value) &&
                  (string.IsNullOrEmpty(_filter.Status) || h.Status == _filter.Status)
              ).SelectMany(h => h.SoInvoiceDebitNoteDetails.Where(d =>
                    string.IsNullOrEmpty(_filter.ItemCode) || d.ItemStore.Item.ItemCode == _filter.ItemCode
                ), (h, d) => new SaleOrderReportDetailReadDto
              {
                  Store = d.ItemStore.Store.StoreCode + " - " + d.ItemStore.Store.StoreNameEn,
                  DocumentType = "Sale Debit Note",
                  DocumentNumber = h.DebitNoteNumber,
                  CreatedDate = h.TransactionDate,
                  CreatedBy = h.CreatedBy.Username,
                  //UpdatedDate = h.UpdatedAt.HasValue ? DateOnly.FromDateTime(h.UpdatedAt.Value) : (DateOnly?)null,
                  //UpdatedBy = h.UpdatedByUser.Username,
                  Status = h.Status,
                  ItemCode = d.ItemStore.Item.ItemCode,
                  Description = d.ItemStore.Item.ItemDescriptionEn,
                  Quantity = d.Qty,
                  ChannelType = "Wholesale",
                  ReferenceNumber = h.CreditNoteNumber,
                  AccountNumber = h.Customer.AccountingCustomerId,
                  Customer = h.Customer.CustomerNameEn,
                  CustomerGroup = h.Customer.CustomerGroup,
                  Currency = h.Customer.Currency.CurrencyCode,
                  Division = d.ItemStore.Item.ItemDivision.DivisionDescription,
                  Department = d.ItemStore.Item.ItemDepartment.DepartmentDescription,
                  Category = d.ItemStore.Item.ItemCategory.CategoryDescription,
                  SubCategory = d.ItemStore.Item.ItemSubCategory.SubCategoryDescription,
                  Segement = d.ItemStore.Item.ItemSegment.SegmentDescription,
                  UomDescription = d.ItemStore.Item.Uom.UomDescription,
                  ItemBatchExpiryDate = d.ExpiryDate.ToString(),
                  UnitCost = d.ItemStore.Item.WholesalePrice.SellPrice,
                  UnitPrice = d.Qty == 0 ? 0 : d.Qty / d.SoInvoiceCreditNoteDetail.TotalAmount,
                  TotalGrossSale = d.SoInvoiceCreditNoteDetail.TotalAmount,
                  TotalAmount = d.SoInvoiceCreditNoteDetail.TotalAmount,
                  TaxAmount = d.SoInvoiceCreditNoteDetail.TaxAmount,
                  TotalNetSale = d.SoInvoiceCreditNoteDetail.TotalAmount - d.SoInvoiceCreditNoteDetail.TaxAmount,
                  Margin = d.SoInvoiceCreditNoteDetail.TotalAmount - (d.Qty * d.ItemStore.Item.WholesalePrice.UnitCostExclTax),
                  MarginPercentage = ((d.SoInvoiceCreditNoteDetail.TotalAmount - d.SoInvoiceCreditNoteDetail.TaxAmount) == 0 ? 0 : (((d.SoInvoiceCreditNoteDetail.TotalAmount - d.SoInvoiceCreditNoteDetail.TaxAmount)
                  - (d.Qty * d.ItemStore.Item.WholesalePrice.UnitCostExclTax)) / (d.SoInvoiceCreditNoteDetail.TotalAmount - d.SoInvoiceCreditNoteDetail.TaxAmount)
                  ) * 100).ToString(),
                  Transporter = h.SoInvoiceCreditNote.OriginalInvoice.DeliveryOrder.Transporter,
                  SalePerson = h.SalePersonUser.Id,
                  SalePersonName = h.SalePersonUser.Username,
                  BillAddress = h.BillingAddress,
                  ShippingTo = h.SoInvoiceCreditNote.OriginalInvoice.DeliveryOrder.ShippingAddress
                });
        }









    }
}
