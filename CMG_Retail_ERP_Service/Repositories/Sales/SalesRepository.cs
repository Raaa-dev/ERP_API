using CMG_Retail_ERP_Service.Enums;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Sales.Dto;
using Microsoft.EntityFrameworkCore;
using MoreLinq;

namespace CMG_Retail_ERP_Service.Repositories.Sales;

public class SalesRepository(RetailErpContext context) : BaseRepository, ISalesRepository
{
    protected override DbContext Context => context;
    public async Task<ItemStockDto[]> CheckStockAsync(string barcode, string storeCode, CancellationToken token = default)
    {

        //if (stocks.Length < 1)
        //{
        var item = await context.ItemMasters.Include(itm => itm.ItemBarcodePrimary).Include(itm => itm.ItemComponentMapItems).FirstOrDefaultAsync(itm => itm.ItemBarcodePrimary != null && itm.ItemBarcodePrimary.Barcode == barcode, token);
        if (item is null) return [];
        int componentId = 0;
        decimal reqQty = 0;
        if (item.ItemType.Equals("postpack", StringComparison.CurrentCultureIgnoreCase))
        {
            if (item.ItemComponentMapItems.Count < 1) return [];
            var component = item.ItemComponentMapItems.First();
            reqQty = component.RequiredQty;
            componentId = component.ComponentItemId;
        }
        var stocks = await context.InventoryStockBalances
                    .Include(iv => iv.Batch)
                    .Include(iv => iv.Store)
                    .Include(iv => iv.Item)
                    .ThenInclude(itm => itm.ItemBarcodePrimary)
                    .Include(iv => iv.Item)
                    .Where(iv => (componentId > 0 && componentId == iv.ItemId && iv.QtyOnHand > reqQty) || (iv.Store.StoreCode == storeCode && iv.Item.ItemBarcodePrimary != null && iv.Item.ItemBarcodePrimary.Barcode == barcode && iv.QtyOnHand > 0)).ToArrayAsync(token);
        if (stocks.Length < 1) return [];
        return [.. stocks.Select(s => new ItemStockDto
        {
            Qty =reqQty>0?Math.Floor(s.QtyOnHand/reqQty): s.QtyOnHand,
            BatchNumber = s.Batch?.BatchNo,
            ExpireDate = s.Batch?.ExpiryDate
        })];
    }

    public async Task<SaveInvoicesDto> SaveInvoices(SaveInvoiceRequestDto[] invoices, CancellationToken token = default)
    {
        var res = new SaveInvoicesDto();
        if (invoices.Length < 1) return res;
        var invalidInvoices = new List<SaveInvoiceRequestDto>();
        foreach (var iv in invoices)
        {
            if (iv.InvoiceItems.Length < 1)
            {
                invalidInvoices.Add(iv);
                res.FailedInvoices.Add(new FailedInvoiceDto { InvoiceNumber = iv.InvoiceNumber, Reason = "Empty items" });
                continue;
            }
            if (iv.InvoicePayments.Length > 0) continue;
            invalidInvoices.Add(iv);
            res.FailedInvoices.Add(new FailedInvoiceDto { InvoiceNumber = iv.InvoiceNumber, Reason = "Empty payments" });
        }
        if (invalidInvoices.Count > 0) invoices = [.. invoices.Where(iv => invalidInvoices.All(v => v.InvoiceNumber != iv.InvoiceNumber))];
        if (invoices.Length < 1) return res;
        var numbers = invoices.Select(i => i.InvoiceNumber).ToArray();
        var existed = await context.SalesReceiptHeaders.Where(s => numbers.Contains(s.ReceiptNumber)).ToArrayAsync(token);
        if (existed.Length > 0)
        {
            res.FailedInvoices.AddRange(existed.Select(e => new FailedInvoiceDto { InvoiceNumber = e.ReceiptNumber, Reason = "Duplicate invoice number" }));
            invoices = [.. invoices.Where(i => existed.All(e => e.ReceiptNumber != i.InvoiceNumber))];
        }
        if (invoices.Length < 1) return res;
        //var trans = await context.Database.BeginTransactionAsync(token);
        var storeCodes = invoices.Select(i => i.StoreId).ToArray();
        var customerIds = invoices.Where(i => !string.IsNullOrEmpty(i.CustomerId)).Select(i => i.CustomerId!).ToArray();
        var storeList = await context.StoreMasters.Where(s => storeCodes.Contains(s.StoreCode)).ToArrayAsync(token);
        var methodCodes = invoices.SelectMany(i => i.InvoicePayments.Select(p => p.PaymentMethodCode)).Distinct().ToArray();
        var methods = await context.PaymentMethodMasters.Where(m => methodCodes.Contains(m.PaymentMethodCode)).ToArrayAsync(token);
        SalesReceiptHeader[] headers = [.. invoices.Select(i => {
            var st =storeList.FirstOrDefault(s => s.StoreCode == i.StoreId);
        var inv=new SalesReceiptHeader
        {
            Id = i.Id,
            CompanyId = st?.CompanyId ?? 0,
            StoreId=st?.Id??0,
            TransactionType=i.InvoiceType.Equals(SalesTypes.REFUND,StringComparison.CurrentCultureIgnoreCase)?SalesTypes.REFUND:SalesTypes.SALES,//check
            
            //Status = "",

            CashierUserId = i.CashierId,
            SalesPersonUserId= i.CashierName,
            TransactionDateTime=i.InvoiceDate,//check
            PosNumber=i.PosId,
            ReceiptNumber=i.InvoiceNumber,

            //Sale Channel = ""
            //Membership = ""
            OriginalReceiptNumber = i.ReferenceNumber,

            TotalGrossSales = i.TotalAmount, //Transaction total amount before discount.
            TotalDiscount=i.DiscountAmount,//check
            TotalNetSales=i.NetAmount,//check
            TaxAmount=i.VatAmount,
            SaleAmountExcTax=i.TotalAmount,//check

            TenderAmount=i.InvoicePayments.Sum(p=>p.AmountUsd+(p.AmountKhr/i.ExchangeRate>0?i.ExchangeRate:4100)),//check
            RoundingAmount=i.ChangedUsd+((i.ChangedKhr??0)/i.ExchangeRate>0? i.ExchangeRate:4100),//check,

            




            //PostingDate= DateTime.Now,//check
            //CustomerMemAccountId = int.TryParse(i.CustomerId, out int cid) ? cid : 0,
            //MembershipId=0,
            
            
            IsDeliveryMartSale = i.IsDeliveryMartSale,
            ShiftId = i.ShiftId.ToString(),
            
            //i.IsRewardProgram
            
            
            
            SalesReceiptDetails=[..i.InvoiceItems.Select(itm=>new SalesReceiptDetail {
                Id=itm.Id,
                ItemBarcode = itm.Barcode,

                TransactionType=i.InvoiceType.Equals(SalesTypes.REFUND,StringComparison.CurrentCultureIgnoreCase)?SalesItemTypes.RETURN_INVENTORY:SalesItemTypes.DEDUCT_INVENTORY,

                ItemCode=itm.Barcode,//check
                //ItemId = 

                PricePerUnit=itm.UnitPrice,
                SalesQty=decimal.Parse(itm.Qty.ToString()),

                BatchNumber=itm.BatchNumber,
                //ExpiryDate = 


                
                SystemPrice=itm.UnitPrice,//check

                RetailTaxCode=itm.TaxCode,
                RetailTaxRate=itm.VatPercentage,

                SaleReceiptId=i.Id,

                TotalSales=itm.TotalPrice,
                DiscountAmount=itm.DiscountAmount,

                TotalNetSales=itm.TotalNetPrice  ,
                TaxAmount=itm.VatAmount,

                SaleAmountExcTax=itm.TotalNetPrice,

                    //itm.TotalNetPriceBeforeBillDiscount
                    //itm.PromotionId
                    //itm.PromotionDetailId
                IsVoid = itm.IsVoided
            })],
            SalesReceiptPayments=[..i.InvoicePayments.Select(p=>{
                var targetPayment=methods.FirstOrDefault(m=>m.PaymentMethodCode==p.PaymentMethodCode);
                var pm=new SalesReceiptPayment {
                SaleReceiptId=i.Id,


                PaymentType=targetPayment?.PaymentMethodType,
                PaymentMethodId=targetPayment?.Id??0,

                CreditCardNumber=p.CardId,
                //MerchantCode =
                TerminalId=i.PosId,
                //ApprovalCode
                //BankTransferNo
                
                VoucherNumber = p.VoucherNumber,
                CouponNumber = p.CouponNumber,

                PaidAmount=p.AmountUsd,
                ChangeAmount=p.ChangedUsd+(p.ChangedKhr/(i.ExchangeRate>0?i.ExchangeRate:4100)),
                
                //RoundingAmount=,

                
                
                        //p.AmountKhr
                        //p.CardOwner
                        //p.ChangedKhr
                        //p.ChangedUsd
            };
                return pm;
            })]
        };
            return inv;
        })];
        try
        {
            context.SalesReceiptHeaders.AddRange(headers);
            await context.SaveChangesAsync(token);
        }
        catch (Exception)
        {
            foreach (var h in headers)
            {
                context.Entry(h).State = EntityState.Detached;
                try
                {
                    context.SalesReceiptHeaders.Add(h);
                    await context.SaveChangesAsync(token);
                }
                catch (Exception e)
                {
                    res.FailedInvoices.Add(new FailedInvoiceDto { InvoiceNumber = h.ReceiptNumber, Reason = e.Message });
                }
            }

        }
        return res;
    }
}
