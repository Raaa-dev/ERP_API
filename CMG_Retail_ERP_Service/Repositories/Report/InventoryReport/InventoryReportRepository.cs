using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Helpers.ExcelHelper.cs;
using CMG_Retail_ERP_Service.Models;
using Microsoft.EntityFrameworkCore;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.CreditNoteMatchingReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.DisposalReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.GoodReturnReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.ImplodeExplodeReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.InvoiceMatchingReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.ReceivingReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.StockTakeAuditReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.StockTakeVarianceReportDto;

namespace CMG_Retail_ERP_Service.Repositories.Report.InventoryReport
{
    public class InventoryReportRepository(RetailErpContext _context, IExcelHelper _excelHelper) : IInventoryReportRepository
    {
        public async Task<List<ImplodeExplodeExcelModel>> ImplodeExplodePreviewAsync(ImplodeExplodeFilterModel filter)
        {
            var query = _context.ImplodeExplodeHeaders.Where(x => x.CompanyId == filter.CompanyId);

            if (filter.StoreId is not null)
            {
                query = query.Where(x => x.StoreId == filter.StoreId);
            }

            if (!string.IsNullOrWhiteSpace(filter.DocumentNumber))
            {
                query = query.Where(x => x.DocumentNumber.Contains(filter.DocumentNumber));
            }

            if (!string.IsNullOrWhiteSpace(filter.PrepackItem))
            {
                query = query.Where(x => x.BomItem.ItemCode.Contains(filter.PrepackItem));
            }
            if (filter.ReasonCodeId.HasValue)
            {
                query = query.Where(x => x.ReasonCodeId == filter.ReasonCodeId.Value);
            }

            query = query.Include(x => x.Company)
                         .Include(x => x.Store)
                         .Include(x => x.ReasonCode)
                         .Include(x => x.BomItem).ThenInclude(b => b.Uom)
                         .Include(x => x.ImplodeExplodeDetails).ThenInclude(x => x.GeneralItemStore).ThenInclude(x => x.Item).ThenInclude(x => x.Uom);

            var rawData = await query.ToListAsync();

            var result = rawData.Select(x => new ImplodeExplodeExcelModel
            {
                CompanyNameEn = x.Company?.CompanyNameEn,
                StoreNameEn = x.Store?.StoreNameEn,
                DocumentNumber = x.DocumentNumber,
                PrePackItem = x.BomItem?.ItemCode,
                UomPrePackSKU = x.BomItem?.Uom?.UomCode,
                BatchNoPrePackSKU = x.BatchNo,
                ExpiryDatePrePackSKU = x.ExpiryDate?.ToString(),
                PrepackQty = x.BomQty.ToString(),
                InnerItem = x.ImplodeExplodeDetails.FirstOrDefault()?.GeneralItemStore?.Item?.ItemCode,
                UomInnerSKU = x.ImplodeExplodeDetails.FirstOrDefault()?.GeneralItemStore?.Item?.Uom?.UomCode,
                InnerQty = x.ImplodeExplodeDetails.FirstOrDefault()?.InnerQty.ToString(),
                ReasonCode = x.ReasonCode.ReasonCode,
                Status = x.Status switch
                {
                    "IMPLODED" => "Transaction Number Already Imploded",
                    "EXPLODED" => "Transaction Number Already Exploded",
                    _ => x.Status
                }
            }).ToList();

            return result;
        }

        public async Task<Stream> ImplodeExplodeAsync(ImplodeExplodeFilterModel filter)
        {
            var excelData = await ImplodeExplodePreviewAsync(filter);
            return _excelHelper.WriteToStream(excelData);
        }

        public async Task<List<ReceivingExcelModel>> ReceivingPreviewAsync(ReceivingFilterModel filter)
        {
            var query = _context.GoodReceivingHeaders.Where(x => x.CompanyId == filter.CompanyId);

            if (filter.StoreId is not null)
            {
                query = query.Where(x => x.ReceivingStoreId == filter.StoreId);
            }

            if (!string.IsNullOrWhiteSpace(filter.GrNumber))
            {
                query = query.Where(x => x.GrNumber.Contains(filter.GrNumber));
            }

            if (filter.PoId.HasValue)
            {
                query = query.Where(x => x.PoId == filter.PoId.Value);
            }

            if (filter.SupplierId.HasValue)
            {
                query = query.Where(x => x.SupplierId == filter.SupplierId.Value);
            }

            if (filter.SupplierContractId.HasValue)
            {
                query = query.Where(x => x.SupplierContractId == filter.SupplierContractId.Value);
            }

            if (filter.GrDate.HasValue)
            {
                var date = filter.GrDate.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(x => x.Status == "SUBMITTED" &&
                                         x.GrDate.HasValue &&
                                         x.GrDate.Value.Date == date.Date);
            }

            if (filter.CompletedGrDate.HasValue)
            {
                var date = filter.CompletedGrDate.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(x => x.Status == "COMPLETED_RECEIVED" &&
                                         x.GrDate.HasValue &&
                                         x.GrDate.Value.Date == date.Date);
            }

            query = query
                .Include(x => x.Company)
                .Include(x => x.ReceivingStore)
                .Include(x => x.ReceivedByUser)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .Include(x => x.Supplier)
                .Include(x => x.SupplierContract)
                .Include(x => x.Po).ThenInclude(p => p.Currency)     
                .Include(x => x.GoodReceivingDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemBarcodePrimary)
                .Include(x => x.GoodReceivingDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemDivision)     
                .Include(x => x.GoodReceivingDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemCategory)            
                .Include(x => x.GoodReceivingDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemSubCategory)      
                .Include(x => x.GoodReceivingDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemSegment)         
                .Include(x => x.GoodReceivingDetails)
                    .ThenInclude(d => d.PoLine)
                        .ThenInclude(p => p.OrderUom);

            var rawData = await query.ToListAsync();

            var result = rawData.SelectMany(x => x.GoodReceivingDetails.Select(d => new ReceivingExcelModel
            {
                // Header level
                CompanyNameEn = x.Company?.CompanyNameEn,
                StoreNameEn = x.ReceivingStore?.StoreNameEn,
                PoNumber = x.Po?.PurchaseOrderNo,
                PoDate = x.Po?.ReleasedDate?.ToString("yyyy-MM-dd"),
                ReceivingNumber = x.GrNumber,
                ReceivingDate = x.GrDate.HasValue ? DateOnly.FromDateTime(x.GrDate.Value) : null,
                ReceivingBy = x.ReceivedByUser?.Username ?? x.CreatedByUser?.Username,
                CompletedReceivedDate = x.UpdatedAt.HasValue ? DateOnly.FromDateTime(x.UpdatedAt.Value) : null,
                CompletedBy = x.UpdatedByUser?.Username,
                Supplier = x.Supplier?.SupplierNameEn,
                SupplierContract = x.SupplierContract?.ContractCode,
                Currency = x.Po?.Currency?.CurrencyCode,

                // Item classification - from detail item
                DivisionItem = d.Item?.ItemDivision?.DivisionCode,
                DivisionDescription = d.Item?.ItemDivision?.DivisionDescription,
                CategoryItem = d.Item?.ItemCategory?.CategoryCode,
                CategoryName = d.Item?.ItemCategory?.CategoryDescription,
                SubCategoryItem = d.Item?.ItemSubCategory?.SubCategoryCode,
                SubCategoryDescription = d.Item?.ItemSubCategory?.SubCategoryDescription,
                SegmentItem = d.Item?.ItemSegment?.SegmentCode,
                SegmentDescription = d.Item?.ItemSegment?.SegmentDescription,

                Status = x.Status switch
                {
                    "REJECTED" => "Rejected",
                    "SUBMITTED" => "Received",
                    "PENDING_LCF" => "Pending Landing Cost Factor",
                    "COMPLETED_RECEIVED" => "Completed Received",
                    "COMPLETED_MATCHING" => "Completed Matching",
                    _ => x.Status
                },

                // Detail level
                ItemCode = d.Item?.ItemCode,
                ItemDescription = d.Item?.ItemDescriptionEn,
                ItemBarCode = d.Item?.ItemBarcodePrimary?.Barcode,
                Uom = d.PoLine?.OrderUom?.UomCode,
                BatchNo = d.BatchNo,
                ExpiryDate = d.ExpiryDate?.ToString(),
                PoQuantity = d.PoOrderQty.ToString(),
                PoFocQuantity = d.PoFocQty.ToString(),
                ReceivedQuantity = d.ReceivingQty.ToString(),
                UnitCost = d.PoLine?.UnitCostExclTax.ToString(),
                CostTaxCode = d.PoLine?.PurchaseTaxRatePercentage == 0 ? "V0" : "V1",
                CostTaxAmount = (d.PoLine?.NetCost - d.PoLine?.NetCostExclTax)?.ToString(),
                TotalCostWithOutTax = d.PoLine?.NetCostExclTax.ToString(),
                TotalCostWithTax = d.PoLine?.NetCost.ToString(),

            })).ToList();
            return result;
        }


        public async Task<Stream> ReceivingAsync(ReceivingFilterModel filter)
        {
            var excelData = await ReceivingPreviewAsync(filter);
            return _excelHelper.WriteToStream(excelData);
        }

        public async Task<List<InvoiceMatchingExcelModel>> InvoiceMatchingPreviewAsync(InvoiceMatchingFilterModel filter)
        {
            var query = _context.InvoiceMatchingHeaders.Where(x => x.CompanyId == filter.CompanyId).AsQueryable();

            if (filter.StoreId.HasValue)
                query = query.Where(x => x.StoreId == filter.StoreId.Value);

            if (!string.IsNullOrWhiteSpace(filter.MatchNumber))
                query = query.Where(x => x.MatchNumber.Contains(filter.MatchNumber));

            if (filter.SupplierId.HasValue)
                query = query.Where(x => x.SupplierId == filter.SupplierId.Value);

            if (filter.SupplierContractId.HasValue)
                query = query.Where(x => x.SupplierContractId == filter.SupplierContractId.Value);

            if (!string.IsNullOrWhiteSpace(filter.PoNumber))
                query = query.Where(x => x.InvoiceMatchingProformaInvoices
                    .Any(p => p.Gr.Po.PurchaseOrderNo.Contains(filter.PoNumber)));

            if (!string.IsNullOrWhiteSpace(filter.ReceivingNumber))
                query = query.Where(x => x.InvoiceMatchingProformaInvoices
                    .Any(p => p.Gr.GrNumber.Contains(filter.ReceivingNumber)));

            if (!string.IsNullOrWhiteSpace(filter.ItemCode))
                query = query.Where(x => x.InvoiceMatchingProformaInvoices.Any(p => p.Item.ItemCode.Contains(filter.ItemCode)));

            if (!string.IsNullOrWhiteSpace(filter.InvoiceNumber))
                query = query.Where(x => x.InvoiceMatchingInvoices.Any(i => i.InvoiceNumber.Contains(filter.InvoiceNumber)));

            if (!string.IsNullOrWhiteSpace(filter.InvoiceType))
                query = query.Where(x => x.InvoiceMatchingProformaInvoices.Any(p => p.Type == filter.InvoiceType));

            if (filter.InvoiceDate.HasValue)
            {
                var invoiceDate = filter.InvoiceDate.Value; // DateOnly
                query = query.Where(x => x.InvoiceMatchingInvoices.Any(i => i.InvoiceDate == invoiceDate));
            }

            if (filter.CreateDate.HasValue)
            {
                int y = filter.CreateDate.Value.Year, m = filter.CreateDate.Value.Month, d = filter.CreateDate.Value.Day;
                query = query.Where(x => x.CreatedAt.HasValue &&
                    x.CreatedAt.Value.Year == y && x.CreatedAt.Value.Month == m && x.CreatedAt.Value.Day == d);
            }

            if (filter.CompletedDate.HasValue)
            {
                int y = filter.CompletedDate.Value.Year, m = filter.CompletedDate.Value.Month, d = filter.CompletedDate.Value.Day;
                query = query.Where(x => x.UpdatedAt.HasValue &&
                    x.UpdatedAt.Value.Year == y && x.UpdatedAt.Value.Month == m && x.UpdatedAt.Value.Day == d);
            }

            query = query
                .Include(x => x.Company)
                .Include(x => x.Store)
                .Include(x => x.Supplier)
                .Include(x => x.SupplierContract)
                .Include(x => x.Currency)
                .Include(x => x.CreditTerm)
                .Include(x => x.TaxRate)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .Include(x => x.InvoiceMatchingInvoices)
                    .ThenInclude(i => i.Tax)
                .Include(x => x.InvoiceMatchingProformaInvoices)
                    .ThenInclude(p => p.Gr)
                        .ThenInclude(g => g.Po)
                .Include(x => x.InvoiceMatchingProformaInvoices)
                    .ThenInclude(p => p.GrLine)  
                .Include(x => x.InvoiceMatchingProformaInvoices)
                    .ThenInclude(p => p.ItemStore)    
                .Include(x => x.InvoiceMatchingProformaInvoices)
                    .ThenInclude(p => p.Item)
                        .ThenInclude(i => i.ItemBarcodePrimary);

            var rawData = await query.ToListAsync();

            var result = rawData.Select(x =>
            {
                var invoice = x.InvoiceMatchingInvoices.FirstOrDefault();
                var pfi = x.InvoiceMatchingProformaInvoices.FirstOrDefault();

                return new InvoiceMatchingExcelModel
                {
                    CompanyNameEn = x.Company?.CompanyNameEn,
                    StoreNameEn = x.Store?.StoreNameEn,
                    MatchNumber = x.MatchNumber,
                    Supplier = x.Supplier?.SupplierNameEn,
                    SupplierContract = x.SupplierContract?.ContractCode,
                    CreditTerm = x.CreditTerm?.CreditTermDescription,
                    Status = x.Status switch
                    {
                        "PENDING" => "Pending",
                        "SUBMITTED" => "Submitted",
                        "COMPLETED_MATCHING" => "Completed Matching",
                        _ => x.Status
                    },
                    InvoiceType = pfi?.Type,
                    CreatedBy = x.CreatedByUser?.Username,
                    CreatedDate = x.CreatedAt?.ToString("yyyy-MM-dd"),
                    CompletedBy = x.UpdatedByUser?.Username,
                    CompletedDate = x.UpdatedAt?.ToString("yyyy-MM-dd"),
                    InvoiceNumber = invoice?.InvoiceNumber,
                    InvoiceReceivedDate = invoice?.InvoiceReceivedDate.ToString(),
                    InvoiceDate = invoice?.InvoiceDate.ToString(),
                    PoNumber = pfi?.Gr?.Po?.PurchaseOrderNo,
                    ReceivingNumber = pfi?.Gr?.GrNumber,
                    CurrencyCode = x.Currency?.CurrencyCode,
                    TotalPurchaseExclTax = x.PfiTotalAmountExclTax.ToString(),
                    TotalInvoiceExclTax = x.InvoiceTotalAmtExclTax.ToString(),
                    TotalInvoiceTaxAmount = x.InvoiceTotalTaxAmount.ToString(),
                    TaxRate = x.TaxRate?.TaxCode,
                    TotalInvoiceInclTax = x.InvoiceTotalAmountInclTax.ToString(),
                    ToleranceAmount = x.TotalToleranceAmount.ToString(),
                    VarianceAmount = x.TotalVarianceAmount.ToString(),
                };
            }).ToList();

            return result;
        }
        public async Task<Stream> InvoiceMatchingAsync(InvoiceMatchingFilterModel filter)
        {
            var excelData = await InvoiceMatchingPreviewAsync(filter);
            return _excelHelper.WriteToStream(excelData);
        }

        public async Task<List<GoodReturnExcelModel>> GoodReturnPreviewAsync(GoodReturnFilterModel filter)
        {
            var query = _context.GoodsReturnHeaders.Where(x => x.CompanyId == filter.CompanyId).AsQueryable();

            if (filter.StoreId.HasValue)
                query = query.Where(x => x.StoreId == filter.StoreId.Value);

            if (filter.SupplierId.HasValue)
                query = query.Where(x => x.SupplierId == filter.SupplierId.Value);

            if (!string.IsNullOrWhiteSpace(filter.ReturnStatus))
                query = query.Where(x => x.Status == filter.ReturnStatus);

            if (!string.IsNullOrWhiteSpace(filter.ItemCode))
                query = query.Where(x => x.GoodsReturnDetails.Any(d => d.Item.ItemCode.Contains(filter.ItemCode)));

            if (filter.CreatedDate.HasValue)
            {
                int y = filter.CreatedDate.Value.Year, m = filter.CreatedDate.Value.Month, d = filter.CreatedDate.Value.Day;
                query = query.Where(x => x.CreatedAt.HasValue &&
                    x.CreatedAt.Value.Year == y && x.CreatedAt.Value.Month == m && x.CreatedAt.Value.Day == d);
            }

            if (filter.CompletedDate.HasValue)
            {
                int y = filter.CompletedDate.Value.Year, m = filter.CompletedDate.Value.Month, d = filter.CompletedDate.Value.Day;
                query = query.Where(x => x.CollectedDate.HasValue &&
                    x.CollectedDate.Value.Year == y && x.CollectedDate.Value.Month == m && x.CollectedDate.Value.Day == d);
            }

            query = query
                .Include(x => x.Company)
                .Include(x => x.Store)
                .Include(x => x.Supplier)
                .Include(x => x.SupplierContract)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .Include(x => x.CollectedByUser)
                .Include(x => x.GoodsReturnDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.Uom)
                .Include(x => x.GoodsReturnDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemBarcodePrimary)
                .Include(x => x.GoodsReturnDetails)
                    .ThenInclude(d => d.ItemStore)
                .Include(x => x.GoodsReturnCollectionHeaders)
                    .ThenInclude(ch => ch.GoodsReturnCollectionDetails)
                        .ThenInclude(cd => cd.Item)
                .Include(x => x.GoodsReturnCollectionHeaders)
                    .ThenInclude(ch => ch.CollectedByUser);

            var rawData = await query.ToListAsync();

            var result = rawData.SelectMany(x =>
            {
                // Get collection header (one per return)
                var collectionHeader = x.GoodsReturnCollectionHeaders.FirstOrDefault();

                return x.GoodsReturnDetails.Select(d =>
                {
                    // Match collection detail to return detail
                    var collectionDetail = collectionHeader?.GoodsReturnCollectionDetails
                        .FirstOrDefault(cd => cd.GrnDetailId == d.Id);

                    var returnQty = d.Qty;
                    var collectQty = collectionDetail?.CollectQty ?? 0;
                    var varianceQty = returnQty - collectQty;

                    return new GoodReturnExcelModel
                    {
                        // Header level
                        CompanyNameEn = x.Company?.CompanyNameEn,
                        StoreNameEn = x.Store?.StoreNameEn,
                        ReturnNumber = x.ReturnNumber,
                        CreatedDate = x.CreatedAt?.ToString("yyyy-MM-dd"),
                        CreatedBy = x.CreatedByUser?.Username,
                        ApprovedDate = x.ApprovalDate?.ToString("yyyy-MM-dd"),
                        ApprovedBy = null, // ApprovedByUser nav not on entity - add if needed
                        CollectedDate = collectionHeader?.CollectionDate?.ToString("yyyy-MM-dd"),
                        CollectedBy = collectionHeader?.CollectedByUser?.Username,
                        CollectedMethod = collectionHeader?.CollectMethod,
                        Supplier = x.Supplier?.SupplierNameEn,
                        SupplierContract = x.SupplierContract?.ContractCode,
                        Status = x.Status switch
                        {
                            "DRAFTED" => "Drafted",
                            "SUBMITTED" => "Submitted",
                            "REJECTED" => "Rejected",
                            "APPROVED" => "Approved",
                            "COLLECTED" => "Collected",
                            _ => x.Status
                        },

                        // Detail level
                        ItemCode = d.Item?.ItemCode,
                        ItemDescription = d.Item?.ItemDescriptionEn,
                        BarCode = d.Item?.ItemBarcodePrimary?.Barcode,
                        Uom = d.Item?.Uom?.UomCode,
                        BatchNo = d.BatchNo,
                        ExpiryDate = d.ExpiryDate?.ToString(),
                        PoQuantity = returnQty.ToString(),

                        // Collection detail level
                        ActualCollectQuantity = collectQty.ToString(),
                        VarianceQuantity = varianceQty.ToString(),

                        // Cost fields - not in entity, leave null until cost source is clarified
                        UnitCost = null,
                        CostTaxCode = null,
                        CostTaxRate = null,
                        CostTaxAmount = null,
                        TotalCostInclTax = null,
                        TotalCostExclTax = null,
                    };
                });
            }).ToList();

            return result;
        }
        public async Task<Stream> GoodReturnAsync(GoodReturnFilterModel filter)
        {
            var excelData = await GoodReturnPreviewAsync(filter);
            return _excelHelper.WriteToStream(excelData);
        }

        public async Task<List<CreditNoteMatchingExcelModel>> CreditNoteMatchingPreviewAsync(CreditNoteMatchingFilterModel filter)
        {
            var query = _context.CreditNoteMatchingHeaders.Where(x => x.CompanyId == filter.CompanyId).AsQueryable();

            if (filter.StoreId.HasValue)
                query = query.Where(x => x.StoreId == filter.StoreId.Value);

            if (filter.GoodReturnId.HasValue)
                query = query.Where(x => x.GoodReturnId == filter.GoodReturnId.Value);

            if (filter.SupplierId.HasValue)
                query = query.Where(x => x.GoodReturn.SupplierId == filter.SupplierId.Value);

            if (!string.IsNullOrWhiteSpace(filter.ReturnStatus))
                query = query.Where(x => x.GoodReturn.Status == filter.ReturnStatus);

            if (filter.CreatedDate.HasValue)
            {
                int y = filter.CreatedDate.Value.Year, m = filter.CreatedDate.Value.Month, d = filter.CreatedDate.Value.Day;
                query = query.Where(x => x.CreatedAt.HasValue &&
                    x.CreatedAt.Value.Year == y && x.CreatedAt.Value.Month == m && x.CreatedAt.Value.Day == d);
            }

            if (filter.CompletedDate.HasValue)
            {
                int y = filter.CompletedDate.Value.Year, m = filter.CompletedDate.Value.Month, d = filter.CompletedDate.Value.Day;
                query = query.Where(x => x.UpdatedAt.HasValue &&
                    x.UpdatedAt.Value.Year == y && x.UpdatedAt.Value.Month == m && x.UpdatedAt.Value.Day == d);
            }

            query = query
                .Include(x => x.Company)
                .Include(x => x.Store)
                .Include(x => x.CreatedByUser)
                .Include(x => x.ApprovedByUser)
                .Include(x => x.GoodReturn)
                    .ThenInclude(gr => gr.Supplier)
                .Include(x => x.GoodReturn)
                    .ThenInclude(gr => gr.SupplierContract)
                .Include(x => x.GoodReturn)
                    .ThenInclude(gr => gr.CreatedByUser)
                .Include(x => x.GoodReturn)
                    .ThenInclude(gr => gr.CollectedByUser)
                .Include(x => x.GoodReturn)
                    .ThenInclude(gr => gr.GoodsReturnDetails)
                        .ThenInclude(d => d.Item)
                            .ThenInclude(i => i.Uom)
                .Include(x => x.GoodReturn)
                    .ThenInclude(gr => gr.ReasonCode)
                .Include(x => x.GoodReturn)
                    .ThenInclude(gr => gr.GoodsReturnCollectionHeaders)
                        .ThenInclude(ch => ch.GoodsReturnCollectionDetails)
                .Include(x => x.GoodReturn)
                    .ThenInclude(gr => gr.GoodsReturnCollectionHeaders)
                        .ThenInclude(ch => ch.CollectedByUser);

            var rawData = await query.ToListAsync();

            var result = rawData.Select(x =>
            {
                var gr = x.GoodReturn;
                var collectionHeader = gr?.GoodsReturnCollectionHeaders?.FirstOrDefault();

                var totalReturnQty = gr?.GoodsReturnDetails?.Sum(d => d.Qty) ?? 0;
                var totalCollectQty = collectionHeader?.GoodsReturnCollectionDetails?.Sum(cd => cd.CollectQty) ?? 0;
                var totalVarianceQty = totalReturnQty - totalCollectQty;

                return new CreditNoteMatchingExcelModel
                {
                    // Header — from CreditNoteMatchingHeader
                    CompanyNameEn = x.Company?.CompanyNameEn,
                    StoreNameEn = x.Store?.StoreNameEn,

                    // Return info — from GoodReturn
                    ReturnNumber = gr?.ReturnNumber,
                    SupplierConfirmNote = gr?.SupplierConfirmNote,

                    // Dates/users — CreatedBy from CreditNoteMatchingHeader, ApprovedBy from CreditNoteMatchingHeader.ApprovedByUser
                    CreatedDate = x.CreatedAt?.ToString("yyyy-MM-dd"),
                    CreatedBy = x.CreatedByUser?.Username,
                    ApprovedDate = gr?.ApprovalDate?.ToString("yyyy-MM-dd"),
                    ApprovedBy = x.ApprovedByUser?.Username,

                    // Collection — from GoodsReturnCollectionHeader
                    CollectedDate = collectionHeader?.CollectionDate?.ToString("yyyy-MM-dd"),
                    CollectedBy = collectionHeader?.CollectedByUser?.Username,
                    CollectedMethod = collectionHeader?.CollectMethod,

                    // Supplier
                    Supplier = gr?.Supplier?.SupplierNameEn,
                    SupplierContract = gr?.SupplierContract?.ContractCode,

                    Status = gr?.Status switch
                    {
                        "DRAFTED" => "Drafted",
                        "UPDATED" => "Updated",
                        _ => gr?.Status
                    },

                    // Quantities — rolled up from GoodsReturnDetails & CollectionDetails
                    TotalReturnQuantity = totalReturnQty.ToString(),
                    TotalActualCollectQuantity = totalCollectQty.ToString(),
                    TotalVarianceQuantity = totalVarianceQty.ToString(),

                    // Cost — from CreditNoteMatchingHeader amounts
                    CostTaxRate = x.TaxAmount > 0 ? "V1" : "V0",
                    TotalCost = x.AmountInclTax.ToString(),
                    TotalCostExclTax = x.Amount.ToString(),

                    // Credit note fields — from CreditNoteMatchingHeader
                    Reason = gr?.ReasonCode?.ReasonCodeDescription,
                    CreditNoteDate = x.DocumentDate.ToString("yyyy-MM-dd"),
                    CreditNoteReceivedDate = x.DocumentReceivedDate?.ToString("yyyy-MM-dd"),
                    SupplierCreditNote = x.DocumentNumber,
                    CreditNoteAmountExclTax = x.Amount.ToString(),
                    CreditNoteTaxAmount = x.TaxAmount.ToString(),
                };
            }).ToList();

            return result;
        }

        public async Task<Stream> CreditNoteMatchingAsync(CreditNoteMatchingFilterModel filter)
        {
            var excelData = await CreditNoteMatchingPreviewAsync(filter);
            return _excelHelper.WriteToStream(excelData);
        }


        public async Task<List<DisposalExcelModel>> DisposalPreviewAsync(DisposalFilterModel filter)
        {
            var query = _context.DisposalHeaders.Where(x => x.CompanyId == filter.CompanyId).AsQueryable();

            if (filter.StoreId.HasValue)
                query = query.Where(x => x.StoreId == filter.StoreId.Value);

            if (filter.DivisionId.HasValue)
                query = query.Where(x => x.DivisionId == filter.DivisionId.Value);

            if (filter.DisosalNo.HasValue)
                query = query.Where(x => x.DisposalNumber.Contains(filter.DisosalNo.Value.ToString()));

            if (filter.Reason.HasValue)
                query = query.Where(x => x.ReasonCodeId == filter.Reason.Value);

            if (!string.IsNullOrWhiteSpace(filter.Status))
                query = query.Where(x => x.Status == filter.Status);

            if (!string.IsNullOrWhiteSpace(filter.ItemCode))
                query = query.Where(x => x.DisposalDetails.Any(d => d.Item.ItemCode.Contains(filter.ItemCode)));

            if (filter.CreatedDate.HasValue)
            {
                int y = filter.CreatedDate.Value.Year, m = filter.CreatedDate.Value.Month, d = filter.CreatedDate.Value.Day;
                query = query.Where(x => x.CreatedAt.HasValue &&
                    x.CreatedAt.Value.Year == y && x.CreatedAt.Value.Month == m && x.CreatedAt.Value.Day == d);
            }

            if (!string.IsNullOrWhiteSpace(filter.CreatedBy))
                query = query.Where(x => x.CreatedByUser.Username.Contains(filter.CreatedBy));

            query = query
                .Include(x => x.Company)
                .Include(x => x.Store)
                .Include(x => x.Division)
                .Include(x => x.ReasonCode)
                .Include(x => x.CreatedByUser)
                .Include(x => x.DisposalDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.Uom)
                .Include(x => x.DisposalDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemBarcodePrimary)
                .Include(x => x.DisposalDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemDivision)
                .Include(x => x.DisposalDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemDepartment)
                .Include(x => x.DisposalDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemCategory)
                .Include(x => x.DisposalDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemSubCategory)
                .Include(x => x.DisposalDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemSegment)
                .Include(x => x.DisposalDetails)
                     .ThenInclude(d => d.ItemStore);

            var rawData = await query.ToListAsync();

            var disposalIds = rawData.Select(x => x.Id).ToList();
            var workflows = await _context.WorkflowStatusHistories
                .Where(w => w.EntityType == "DISPOSAL" && disposalIds.Contains(w.EntityId))
                .Include(w => w.CreatedByUser)
                .ToListAsync();

            var workflowLookup = workflows.ToLookup(w => w.EntityId);

            var filteredData = rawData.AsEnumerable();

            if (filter.ApprovedDate.HasValue)
            {
                filteredData = filteredData.Where(x =>
                    workflowLookup[x.Id]
                        .Where(w => w.Action == "APPROVE")
                        .Any(w => w.CreatedAt.HasValue &&
                                  DateOnly.FromDateTime(w.CreatedAt.Value) == filter.ApprovedDate.Value));
            }

            if (!string.IsNullOrWhiteSpace(filter.ApprovedBy))
            {
                filteredData = filteredData.Where(x =>
                    workflowLookup[x.Id]
                        .Where(w => w.Action == "APPROVE")
                        .Any(w => w.CreatedByUser.Username.Contains(filter.ApprovedBy)));
            }

            var result = filteredData.SelectMany(x =>
            {
                var history = workflowLookup[x.Id];

                var approveEntry = history
                    .Where(w => w.Action == "APPROVE")
                    .OrderByDescending(w => w.CreatedAt)
                    .FirstOrDefault();

                var rejectEntry = history
                    .Where(w => w.Action == "REJECT")
                    .OrderByDescending(w => w.CreatedAt)
                    .FirstOrDefault();

                return x.DisposalDetails.Select(d => new DisposalExcelModel
                {
                    CompanyNameEn = x.Company?.CompanyNameEn,
                    StoreNameEn = x.Store?.StoreNameEn,
                    DisposalNo = x.DisposalNumber,
                    CreatedDate = x.CreatedAt?.ToString("yyyy-MM-dd"),
                    CreatedBy = x.CreatedByUser?.Username,
                    ApprovedDate = approveEntry?.CreatedAt?.ToString("yyyy-MM-dd"),
                    ApprovedBy = approveEntry?.CreatedByUser?.Username,
                    RejectedDate = rejectEntry?.CreatedAt?.ToString("yyyy-MM-dd"),
                    RejectedBy = rejectEntry?.CreatedByUser?.Username,
                    Reason = x.ReasonCode?.ReasonCodeDescription,
                    Status = x.Status switch
                    {
                        "DRAFTED" => "Drafted",
                        "SUBMITTED" => "Submitted",
                        "APPROVED" => "Approved",
                        "REJECTED" => "Rejected",
                        _ => x.Status
                    },
                    ItemCode = d.Item?.ItemCode,
                    ItemDescription = d.Item?.ItemDescriptionEn,
                    BarCode = d.Item?.ItemBarcodePrimary?.Barcode,
                    UOM = d.Item?.Uom?.UomCode,
                    BatchNo = d.BatchNo,
                    ExpiryDate = d.ExpiryDate?.ToString(),
                    Division = d.Item?.ItemDivision?.DivisionCode,
                    Department = d.Item?.ItemDepartment?.DepartmentCode,
                    Category = d.Item?.ItemCategory?.CategoryCode,
                    SubCategory = d.Item?.ItemSubCategory?.SubCategoryCode,
                    Segment = d.Item?.ItemSegment?.SegmentCode,
                    Quantity = d.Qty.ToString(),
                    UnitCost = null,
                    CostTax = null,
                    TotalCostTaxAmount = null,
                    TotalCostWOtax = null,  
                    TotalCostWtax = null,
                });
            }).ToList();

            return result;
        }

        public async Task<Stream> DisposalAsync(DisposalFilterModel filter)
        {
            var excelData = await DisposalPreviewAsync(filter);
            return _excelHelper.WriteToStream(excelData);
        }


        public async Task<List<StockTakeVarianceExcelModel>> StockTakeVariancePreviewAsync(StockTakeVarianceFilterModel filter)
        {

            if (!await _context.CompanyMasters.AnyAsync(x => x.Id == filter.CompanyId))
                throw new NotFoundException($"Company with ID {filter.CompanyId} not found.");

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == filter.StoreId))
                throw new NotFoundException($"Store with ID {filter.StoreId} not found.");
            
            if (!await _context.StockTakePlanHeaders
                    .AnyAsync(x => x.PlanId != null && x.PlanId.ToLower().Contains(filter.PlanId.ToLower())))
            {
                throw new ValidationException($"Plan ID '{filter.PlanId}' not found.");
            }


            var query = _context.StockTakePlanHeaders
                .Where(x => x.CompanyId == filter.CompanyId)
                .AsQueryable();

            if (filter.StoreId.HasValue)
                query = query.Where(x => x.StoreId == filter.StoreId.Value);
          

            if (!string.IsNullOrWhiteSpace(filter.PlanId))
                query = query.Where(x => x.PlanId.ToLower().Contains(filter.PlanId));

            if (!string.IsNullOrWhiteSpace(filter.StockTakePlan))
                query = query.Where(x => x.PlanName.ToLower().Contains(filter.StockTakePlan));


            query = query
                .Include(x => x.Company)
                .Include(x => x.Store)

                .Include(x => x.CreatedByUser)
                .Include(x => x.StockTakePlanDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.Uom)
                .Include(x => x.StockTakePlanDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemBarcodePrimary)
                .Include(x => x.StockTakePlanDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemDivision)
                .Include(x => x.StockTakePlanDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemDepartment)
                .Include(x => x.StockTakePlanDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemCategory)
                .Include(x => x.StockTakePlanDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemSubCategory)
                .Include(x => x.StockTakePlanDetails)
                    .ThenInclude(d => d.Item)
                        .ThenInclude(i => i.ItemSegment);

            var rawData = await query.ToListAsync();

            var planIds = rawData.Select(x => x.Id).ToList();
            


            var filteredData = rawData.AsEnumerable();

           
            var result = filteredData.SelectMany(x =>
            {
                

                return x.StockTakePlanDetails.Select(d => new StockTakeVarianceExcelModel
                {
                    Company = x.Company?.CompanyNameEn,
                    Store = x.Store?.StoreNameEn,
                    PlanId = x.PlanId,
                    StockTakePlan = x.PlanName,
                    ItemCode = d.Item?.ItemCode,
                    ItemDescription = d.Item?.ItemDescriptionEn,
                    Barcode = d.Item?.ItemBarcodePrimary?.Barcode,
                    UOM = d.Item?.Uom?.UomDescription,
                    //BatchNo = d.BatchNo,
                    //ExpiryDate = d.ExpiryDate?.ToString(),
                    Division = d.Item?.ItemDivision?.DivisionDescription,
                    Department = d.Item?.ItemDepartment?.DepartmentDescription,
                    Category = d.Item?.ItemCategory?.CategoryDescription,
                    SubCategory = d.Item?.ItemSubCategory?.SubCategoryDescription,
                    Segment = d.Item?.ItemSegment?.SegmentDescription,
                    BookedValueQty = d.BookedValueQty != null ? d.BookedValueQty.ToString() : "",
                    ActualCountQty = d.ActualCountQty != null ? d.ActualCountQty.ToString() : "",
                    AdjustmentQty = d.AdjustmentQty != null ? d.AdjustmentQty.ToString() : "",
                    TotalVarianceQty = d.TotalVarianceQty != null ? d.TotalVarianceQty.ToString() : ""
                });
            }).ToList();

            return result;
        }

        public async Task<Stream> StockTakeVarianceAsync(StockTakeVarianceFilterModel filter)
        {
            var excelData = await StockTakeVariancePreviewAsync(filter);
            return _excelHelper.WriteToStream(excelData);
        }



        public async Task<List<StockTakeAuditExcelModel>> StockTakeAuditPreviewAsync(StockTakeAuditFilterModel filter)
        {

            if (!await _context.CompanyMasters.AnyAsync(x => x.Id == filter.CompanyId))
                throw new NotFoundException($"Company with ID {filter.CompanyId} not found.");

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == filter.StoreId))
                throw new NotFoundException($"Store with ID {filter.StoreId} not found.");

            if (!await _context.StockTakePlanHeaders
                    .AnyAsync(x => x.PlanId != null && x.PlanId.ToLower().Contains(filter.PlanId.ToLower())))
            {
                throw new ValidationException($"Plan ID '{filter.PlanId}' not found.");
            }


            var query = _context.StockTakeAdjustmentAudits
                .Include(x => x.StockTakePlan)
                .Where(x => x.CompanyId == filter.CompanyId)
                .AsQueryable();

            if (filter.StoreId.HasValue)
                query = query.Where(x => x.StoreId == filter.StoreId.Value);


            if (!string.IsNullOrWhiteSpace(filter.PlanId))
                query = query.Where(x => x.StockTakePlan.PlanId.ToLower().Contains(filter.PlanId));

            if (!string.IsNullOrWhiteSpace(filter.StockTakePlan))
                query = query.Where(x => x.StockTakePlan.PlanName.ToLower().Contains(filter.StockTakePlan));


            query = query
                .Include(x => x.Company)
                .Include(x => x.Store)
                .Include(x => x.Item)
                    .ThenInclude(i => i.ItemBarcodePrimary)
                .Include(x => x.Item)
                    .ThenInclude(i => i.Uom)
                .Include(x => x.ItemDivision);

            var rawData = await query.ToListAsync();

            var result = rawData.Select(x => new StockTakeAuditExcelModel
            {
                Company = x.Company?.CompanyNameEn,
                Store = x.Store?.StoreNameEn,
                PlanId = x.StockTakePlan.PlanId,
                StockTakePlan = x.StockTakePlan.PlanName,
                ItemCode = x.Item?.ItemCode,
                ItemDescription = x.Item?.ItemDescriptionEn,
                Barcode = x.Item?.ItemBarcodePrimary?.Barcode,
                UOM = x.Item?.Uom?.UomDescription,
                BatchNo = x.BatchNo,
                ExpiryDate = x.ExpiryDate?.ToString("yyyy-MM-dd"),
                Action = x.Action, // change if your property name is different
                CountedQty = x.CountedQty != null ? x.CountedQty.ToString() : null
            }).ToList();

            return result;
        }

        public async Task<Stream> StockTakeAuditAsync(StockTakeAuditFilterModel filter)
        {
            var excelData = await StockTakeAuditPreviewAsync(filter);
            return _excelHelper.WriteToStream(excelData);
        }



    }
}
