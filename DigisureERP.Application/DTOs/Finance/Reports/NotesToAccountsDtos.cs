namespace DigisureERP.Application.DTOs.Finance.Reports;

public class NotesToAccountsMetaDto
{
    public DateTime AsOnDate     { get; set; }
    public DateTime ToDate       { get; set; }
    public DateTime FromDate     { get; set; }
    public DateTime PrevAsOnDate { get; set; }
    public DateTime PrevToDate   { get; set; }
    public DateTime PrevFromDate { get; set; }
}

public class NotesToAccountsHeaderDto
{
    public decimal  BsCode     { get; set; }
    public string   BsName     { get; set; } = string.Empty;
    public byte     BsNature   { get; set; }
    public short    PrintOrder { get; set; }
    public string?  NoteNumber { get; set; }
}

public class NotesToAccountsLineDto
{
    public string   GroupCode    { get; set; } = string.Empty;
    public string   GroupName    { get; set; } = string.Empty;
    public decimal  BsCode       { get; set; }
    public int?     DisplayOrder { get; set; }
    public decimal  BsNet        { get; set; }
    public decimal  PrevBsNet    { get; set; }
    public decimal  PlNet        { get; set; }
    public decimal  PrevPlNet    { get; set; }
}

public class NotesToAccountsResultDto
{
    public bool                           Success { get; set; }
    public string                         Message { get; set; } = string.Empty;
    public NotesToAccountsMetaDto?        Meta    { get; set; }
    public List<NotesToAccountsHeaderDto> Notes   { get; set; } = [];
    public List<NotesToAccountsLineDto>   Lines   { get; set; } = [];
}
