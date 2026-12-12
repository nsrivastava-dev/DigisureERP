//==============================Application@DTOs================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 31 Oct 2026
//============================================================================
namespace DigisureERP.Application.DTOs.Finance.Activities;

public class CanePurchaseFetchRequestDto
{
    public string PurDate { get; set; } = string.Empty;  // dd-MMM-yyyy
    public int    Season  { get; set; }
}

public class CanePurchaseLineDto
{
    public string  Date     { get; set; } = string.Empty;
    public string  SapCode  { get; set; } = string.Empty;
    public int     SocCd    { get; set; }
    public string  SocName  { get; set; } = string.Empty;
    public decimal DayQty   { get; set; }
    public decimal DayValue { get; set; }
}

public class CanePurchaseFetchResultDto
{
    public bool                         Success  { get; set; }
    public bool                         Locked   { get; set; }
    public string?                      RefNo    { get; set; }
    public string?                      Message  { get; set; }
    public int                          Count    { get; set; }
    public List<CanePurchaseLineDto>    Data     { get; set; } = [];
    public decimal                      Total    { get; set; }
    public decimal                      TotalQty { get; set; }
}

public class CanePurchasePostRequestDto
{
    public string  PurDate     { get; set; } = string.Empty;  // dd-MMM-yyyy
    public int     Season      { get; set; }
    public DateTime VoucherDate { get; set; }
    public string  Narration   { get; set; } = string.Empty;
    public List<CanePurchaseLineDto> Lines { get; set; } = [];
}

public class CanePurchasePostResultDto
{
    public bool    Success       { get; set; }
    public string  Message       { get; set; } = string.Empty;
    public string? Code          { get; set; }
    public int     VoucherNumber { get; set; }
    public string? LockMessage   { get; set; }
}

public class CanePurchaseVoucherLineJson
{
    public string AcCode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Qty { get; set; }
    public bool DbCr { get; set; }  // false=Debit(0), true=Credit(1)
    public string? Narr1 { get; set; }  // Narration 1: Cane Purchase for <date>
    public string? Narr2 { get; set; }  // Narration 2: society name
}