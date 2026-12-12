namespace DigisureERP.Application.DTOs.Sales.Activities
{
    #region SalePaymentReceiptDto

    public class SalePaymentReceiptDto
    {
        public short DataPeriod { get; set; }
        public int PaymentReceiptNumber { get; set; }
        public DateTime PaymentReceiptDate { get; set; }

        public int PartyCode { get; set; }
        public string? PartyName { get; set; }
        public byte ProductCode { get; set; }

        // Sale Advice / Deal-SO
        public int? SaleAdviceNumber { get; set; }          // PR_DO_ADVNO
        public short? SaleAdviceDataPeriod { get; set; }    // PR_DO_ADV_DATAPERIOD
        public int? AgentCode { get; set; }                 // SALE_ADVICE.SA_AGENT
        public string? AgentName { get; set; }

        // PO No / Date (PR_DO_NUMBER / PR_DO_DATE)
        public string? PoNumber { get; set; }
        public DateTime? PoDate { get; set; }

        // Amounts
        public decimal TotalAmount { get; set; }            // PR_AMOUNT
        public decimal? CashAmount { get; set; }
        public decimal? ExtraAmount { get; set; }
        public decimal? AgentAmount { get; set; }           // pr_agent_amt
        public decimal? TdsAmount { get; set; }
        public decimal? CloserAmount { get; set; }          // ? Credit Amt mapping confirm karo
        public decimal? LoanAmount { get; set; }            // ?
        public DateTime? LoanDate { get; set; }             // ?

        // Banks
        public int? BankCode { get; set; }                  // PR_BANK (header)
        public int? DepositBankCode { get; set; }           // pr_depositbank
        public DateTime? DepositDate { get; set; }          // pr_depositdate

        // Voucher posting (read-only for UI)
        public short? VoucherDataPeriod { get; set; }
        public string? VoucherType { get; set; }
        public int? VoucherNumber { get; set; }
        public int? VoucherSerialNumber { get; set; }

        public List<SalePaymentReceiptDetailDto> Details { get; set; } = new();
    }

    #endregion


    #region SalePaymentReceiptDetailDto

    public class SalePaymentReceiptDetailDto
    {
        public byte SerialNumber { get; set; }              // RD_SRNO
        public int? BankCode { get; set; }                  // rd_bank
        public string? BankName { get; set; }
        public string? PayNumber { get; set; }             // TR No. (RD_PAY_NO)
        public DateTime? PayDate { get; set; }             // TR Date
        public decimal? Amount { get; set; }               // TR Amount

        // Voucher posting (read-only for UI)
        public short? VoucherDataPeriod { get; set; }
        public string? VoucherType { get; set; }
        public int? VoucherNumber { get; set; }
        public int? VoucherSerialNumber { get; set; }
        public int? CbsNumber { get; set; }
        public short? CbsDataPeriod { get; set; }
    }

    #endregion


    #region SalePaymentReceiptListDto

    public class SalePaymentReceiptListDto
    {
        public short DataPeriod { get; set; }
        public int PaymentReceiptNumber { get; set; }
        public DateTime PaymentReceiptDate { get; set; }

        public int PartyCode { get; set; }
        public string? PartyName { get; set; }
        public byte ProductCode { get; set; }

        public int? SaleAdviceNumber { get; set; }
        public int? AgentCode { get; set; }
        public string? PoNumber { get; set; }
        public DateTime? PoDate { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal? CashAmount { get; set; }
        public decimal? ExtraAmount { get; set; }
        public decimal? AgentAmount { get; set; }
        public decimal? TdsAmount { get; set; }
    }

    #endregion


    #region SalePaymentReceiptCreateDto

    public class SalePaymentReceiptCreateDto
    {
        public short DataPeriod { get; set; }
        public DateTime PaymentReceiptDate { get; set; }

        public int PartyCode { get; set; }
        public int PaymentReceiptNumber { get; set; }
        public byte ProductCode { get; set; }

        public int? SaleAdviceNumber { get; set; }
        public short? SaleAdviceDataPeriod { get; set; }
        public string? PoNumber { get; set; }
        public DateTime? PoDate { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal? CashAmount { get; set; }
        public decimal? ExtraAmount { get; set; }
        public decimal? AgentAmount { get; set; }
        public decimal? TdsAmount { get; set; }
        public decimal? CloserAmount { get; set; }
        public decimal? LoanAmount { get; set; }
        public DateTime? LoanDate { get; set; }

        public int? BankCode { get; set; }
        public int? DepositBankCode { get; set; }
        public DateTime? DepositDate { get; set; }

        public short? VoucherDataPeriod { get; set; }
        public string? VoucherType { get; set; }
        public int? VoucherNumber { get; set; }
        public int? VoucherSerialNumber { get; set; }

        public List<SalePaymentReceiptDetailDto> Details { get; set; } = new();
    }

    #endregion


    #region SalePaymentReceiptUpdateDto

    public class SalePaymentReceiptUpdateDto
    {
        public DateTime PaymentReceiptDate { get; set; }

        public int PartyCode { get; set; }
        public byte ProductCode { get; set; }

        public int? SaleAdviceNumber { get; set; }
        public short? SaleAdviceDataPeriod { get; set; }
        public string? PoNumber { get; set; }
        public DateTime? PoDate { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal? CashAmount { get; set; }
        public decimal? ExtraAmount { get; set; }
        public decimal? AgentAmount { get; set; }
        public decimal? TdsAmount { get; set; }
        public decimal? CloserAmount { get; set; }
        public decimal? LoanAmount { get; set; }
        public DateTime? LoanDate { get; set; }

        public int? BankCode { get; set; }
        public int? DepositBankCode { get; set; }
        public DateTime? DepositDate { get; set; }

        public List<SalePaymentReceiptDetailDto> Details { get; set; } = new();
    }

    #endregion


    #region SalePaymentReceiptFilterDto

    public class SalePaymentReceiptFilterDto
    {
        public short? DataPeriod { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? PartyFrom { get; set; }
        public int? PartyTo { get; set; }
        public int? NumberFrom { get; set; }
        public int? NumberTo { get; set; }
        public int? AdvNo { get; set; }
    }

    #endregion

    #region SalePaymentReceiptAdviceInfoDto
    public class SalePaymentReceiptAdviceInfoDto
    {
        public int SaleAdviceNumber { get; set; }
        public short SaleAdviceDataPeriod { get; set; }

        public int? PartyCode { get; set; }
        public string? PartyName { get; set; }

        public int? AgentCode { get; set; }
        public string? AgentName { get; set; }

        public string? PoNumber { get; set; }
        public DateTime? PoDate { get; set; }

        // Sirf tab set hota hai jab advice/order ki saari rows ka product ek hi ho
        public int? ProductCode { get; set; }
        public int ProductCount { get; set; }

        // Advice grid (ADV. NO, GRADE, GRADE NAME, QTY, L.QTY, B.QTY)
        public List<SalePaymentReceiptAdviceDetailDto> Details { get; set; } = new();
    }

    public class SalePaymentReceiptAdviceDetailDto
    {
        public int AdviceNo { get; set; }
        public int? GradeCode { get; set; }
        public string? GradeName { get; set; }
        public decimal Qty { get; set; }
        public decimal LQty { get; set; }           // loaded qty
        public decimal BQty => Qty - LQty;          // balance qty, SP se nahi aata
    }
    #endregion

    #region CheckVoucherDetailForPaymentReceipt
    public class CheckVoucherDetailForPaymentReceiptDto
    {
        public decimal? VoucherDetailAmount { get; set; }
        public bool? DebitOrCredit { get; set; }
    }
    #endregion
}
