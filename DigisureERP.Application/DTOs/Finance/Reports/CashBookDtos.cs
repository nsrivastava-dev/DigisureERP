namespace DigisureERP.Application.DTOs.Finance.Reports;

#region CashBookRequestDto
public class CashBookRequestDto
{
    public string CashAccountCode { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public bool PostedOnly { get; set; }
    public bool ShowContra { get; set; } = true;
}
#endregion

#region CashBookRowDto
public class CashBookRowDto
{
    public DateTime VDate { get; set; }
    public string VType { get; set; } = string.Empty;
    public long VNumber { get; set; }
    public string? RefNo { get; set; }
    public DateTime? RefDate { get; set; }
    public string AcCode { get; set; } = string.Empty;
    public string AcName { get; set; } = string.Empty;
    public string Narration { get; set; } = string.Empty;
    public bool DbCr { get; set; }
    public decimal Amount { get; set; }
    public string? RcptNo { get; set; }
    public DateTime? RcptDate { get; set; }
    public string? ChequeNo { get; set; }
    public DateTime? ChequeDate { get; set; }
}
#endregion

#region CashBookSummaryDto
public class CashBookSummaryDto
{
    public decimal OpeningBalance { get; set; }
}
#endregion

#region CashBookResultDto
public class CashBookResultDto
{
    public List<CashBookRowDto> Rows { get; set; } = new();
    public CashBookSummaryDto? Summary { get; set; }
}
#endregion

#region CashBankBookRequestDto
public class CashBankBookRequestDto
{
    public string CashAccountCode { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public bool PostedOnly { get; set; }
    public bool ShowContra { get; set; } = true;
    public int? BankCode1 { get; set; }
    public int? BankCode2 { get; set; }
    public int? BankCode3 { get; set; }
    public bool AllBanks { get; set; }
}
#endregion

#region CashBankBookRowDto
public class CashBankBookRowDto
{
    public DateTime VDate { get; set; }
    public string VType { get; set; } = string.Empty;
    public long VNumber { get; set; }
    public string AcCode { get; set; } = string.Empty;
    public string AcName { get; set; } = string.Empty;
    public string Narration { get; set; } = string.Empty;
    public bool DbCr { get; set; }
    public decimal Amount { get; set; }
    public string BookType { get; set; } = "Cash";
}
#endregion

#region CashBankBookSummaryDto
public class CashBankBookSummaryDto
{
    public decimal CashOpeningBalance { get; set; }
    public decimal? Bank1OpeningBalance { get; set; }
    public decimal? Bank2OpeningBalance { get; set; }
    public decimal? Bank3OpeningBalance { get; set; }
}
#endregion

#region CashBankBookResultDto
public class CashBankBookResultDto
{
    public List<CashBankBookRowDto> Rows { get; set; } = new();
    public CashBankBookSummaryDto? Summary { get; set; }
}
#endregion
