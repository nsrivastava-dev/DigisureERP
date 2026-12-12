namespace DigisureERP.Application.DTOs.Finance.Activities;

public class BankRecoAutoProcessDto
{
    public int      BsBank      { get; set; }
    public string   AccountCode { get; set; } = string.Empty;
    public DateTime AsOnDate    { get; set; }
    public DateTime FromDate    { get; set; }
    public DateTime ToDate      { get; set; }
    public bool     PostedOnly  { get; set; }
    public bool     ShowContra  { get; set; }
    public int      MatchTypes  { get; set; } = 3; // default: bits 0+1 checked (By Cheque/Amount + Multiple Vch)
}

public class BankRecoGetVouchersDto
{
    public int      BsBank        { get; set; }
    public string   AccountCode   { get; set; } = string.Empty;
    public DateTime FromDate      { get; set; }
    public DateTime ToDate        { get; set; }
    public bool     PostedOnly    { get; set; }
    public int      TagFilter     { get; set; } = 2;  // 0=All 1=Tagged 2=Untagged
    public int      ChequeMode    { get; set; } = 0;  // 0=All 1=Single 2=Range
    public string?  ChequeSingle  { get; set; }
    public string?  ChequeFrom    { get; set; }
    public string?  ChequeTo      { get; set; }
    public int      OrderBy       { get; set; } = 0;  // 0=Amount 1=ChequeNo 2=Date
}

public class BankRecoGetBankStatementsDto
{
    public int      BsBank        { get; set; }
    public DateTime FromDate      { get; set; }
    public DateTime ToDate        { get; set; }
    public int      ChequeMode    { get; set; } = 0;
    public string?  ChequeSingle  { get; set; }
    public string?  ChequeFrom    { get; set; }
    public string?  ChequeTo      { get; set; }
    public int      OrderBy       { get; set; } = 0;
}

public class BankRecoManualTagDto
{
    public int      BsBank  { get; set; }
    public DateTime BsDate  { get; set; }
    public int      BsSrNo  { get; set; }
    public List<BankRecoVoucherLineDto> Lines { get; set; } = new();
}

public class BankRecoVoucherLineDto
{
    public string VdType      { get; set; } = string.Empty;
    public long   VdNumber    { get; set; }
    public int    VdSrNo      { get; set; }
    public int    VdDataperiod { get; set; }
}

public class BankRecoVoucherRow
{
    public string   VdType      { get; set; } = string.Empty;
    public long     VdNumber    { get; set; }
    public int      VdSrNo      { get; set; }
    public string?  VdAcCode    { get; set; }
    public decimal  VdAmount    { get; set; }
    public bool     VdDbCr      { get; set; }
    public string?  VdChqNo     { get; set; }
    public DateTime VDate       { get; set; }
    public int?     VdTag       { get; set; }
    public int      VDataperiod { get; set; }
}

public class BankRecoBsRow
{
    public string   BsDate    { get; set; } = string.Empty;
    public int      BsSrNo    { get; set; }
    public decimal  BsAmount  { get; set; }
    public bool     BsDbCr    { get; set; }
    public string?  BsChqNo   { get; set; }
    public int?     BsTag     { get; set; }
    public DateTime BsDateRaw { get; set; }
}

// ── Bank Reconciliation Statement Report ────────────────────────────────────

public class BankRecoStatementDto
{
    public int      BsBank       { get; set; }
    public string   AccountCode  { get; set; } = string.Empty;
    public DateTime FromDate     { get; set; }
    public DateTime ToDate       { get; set; }
    public bool     PostedOnly   { get; set; }
    public bool     ShowContra   { get; set; }
}

public class BankRecoStatementRow
{
    public int       SectionType    { get; set; }
    public DateTime? BookDate       { get; set; }
    public string?   BookType       { get; set; }
    public long?     BookNumber     { get; set; }
    public int?      BookSerial     { get; set; }
    public string?   BookChequeNo   { get; set; }
    public string?   BookChequeName { get; set; }
    public bool?     BookDbCr       { get; set; }
    public decimal?  BookAmount     { get; set; }
    public int?      Tag            { get; set; }
    public DateTime? BankDate       { get; set; }
    public int?      BankSerial     { get; set; }
    public string?   BankChequeNo   { get; set; }
    public bool?     BankDbCr       { get; set; }
    public decimal?  BankAmount     { get; set; }
    public string?   BankDesc       { get; set; }
}

public class BankRecoStatementSummary
{
    public decimal BookOpeningBalance { get; set; }
    public decimal BookClosingBalance { get; set; }
    public decimal BankOpeningBalance { get; set; }
    public decimal BankClosingBalance { get; set; }
}

public class BankRecoStatementResult
{
    public List<BankRecoStatementRow>    Rows    { get; set; } = new();
    public BankRecoStatementSummary?     Summary { get; set; }
}
