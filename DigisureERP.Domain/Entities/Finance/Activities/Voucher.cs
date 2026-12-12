namespace DigisureERP.Domain.Entities.Finance.Activities;

public class Voucher
{
    public short    DataPeriod  { get; set; }
    public string   Type        { get; set; } = string.Empty;
    public int      Number      { get; set; }
    public DateTime Date        { get; set; }
    public int      Transactions { get; set; }
    public string   Entry       { get; set; } = string.Empty;
    public string?  Pass        { get; set; }
    public string?  Post        { get; set; }
    public string?  Sanction    { get; set; }
    public string?  Narration   { get; set; }
    public int?     BhCode      { get; set; }
    public short?   Encls       { get; set; }
    public int?     RtgsNo      { get; set; }
    public int? SalesReceiptNo { get; set; }
    public int? SalesReceiptDataPeriod { get; set; }
}
