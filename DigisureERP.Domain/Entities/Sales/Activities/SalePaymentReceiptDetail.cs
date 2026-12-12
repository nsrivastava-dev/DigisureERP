using System;

//==============================Domain@Entities===============================
//== AUTHOR NAME : Gaurav Shukla
//== CREATE DATE : 13 Oct 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Sales.Activities;

public class SalePaymentReceiptDetail
{
    public short DataPeriod { get; set; }                 // RD_Dataperiod
    public int PaymentReceiptNumber { get; set; }         // RD_NUMBER
    public byte SerialNumber { get; set; }                // RD_SRNO
    public string? PayNumber { get; set; }                // RD_PAY_NO (TR No.)
    public DateTime? PayDate { get; set; }                // RD_PAY_DATE (TR Date)
    public decimal? Amount { get; set; }                  // RD_AMOUNT (TR Amount)
    public int? BankCode { get; set; }                    // rd_bank
   // public int? CbsNumber { get; set; }                   // RD_CBS_NO
    //public short? CbsDataPeriod { get; set; }             // RD_CBS_DATAPERIOD
                                                          // Voucher posting (read-only for UI)
    public short? VoucherDataPeriod { get; set; }
    public string? VoucherType { get; set; }
    public int? VoucherNumber { get; set; }
    public int? VoucherSerialNumber { get; set; }
}
