namespace DigisureERP.Domain.Entities.Finance.Activities;

public class VoucherDetail
{
    public short    DataPeriod    { get; set; }
    public string   Type          { get; set; } = string.Empty;
    public int      Number        { get; set; }
    public int      SrNo          { get; set; }
    public string   AcCode        { get; set; } = string.Empty;
    public decimal  Amount        { get; set; }
    public bool     DbCr          { get; set; }
    public decimal? Qty           { get; set; }
    public string?  CcDetail      { get; set; }
    public short?   CcCode        { get; set; }
    public string?  Narr1         { get; set; }
    public string?  Narr2         { get; set; }
    public string?  Narr3         { get; set; }
    public string?  ChqName       { get; set; }
    public int?     RcptNo        { get; set; }
    public DateTime? RcptDate     { get; set; }
    public byte?    Tag           { get; set; }
    public int?     RefNo         { get; set; }
    public DateTime? RefDate      { get; set; }
    public string?  ChqNo         { get; set; }
    public DateTime? ChqDate      { get; set; }
    public int?     BankCode      { get; set; }
    public DateTime? BankDate     { get; set; }
    public int?     BankSerial    { get; set; }
    public string?  CtType        { get; set; }
    public int?     CtNumber      { get; set; }
    public int?     CtSrNo        { get; set; }
    public bool?    Contra        { get; set; }
    public string?  BillVchType   { get; set; }
    public int?     BillVchNumber { get; set; }
    public short?   BillVchSrno   { get; set; }
    public string?  PoNo          { get; set; }
    public DateTime? PoDate       { get; set; }
    public string?  BillNo        { get; set; }
    public DateTime? BillDate     { get; set; }
    public int? SalesReceiptNo { get; set; }
}
