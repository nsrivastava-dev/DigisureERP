namespace DigisureERP.Application.DTOs.Finance.Reports;

public class BalanceSheetRequestDto
{
    public DateTime  AsOnDate     { get; set; } = DateTime.Today;
    public DateTime? PrevAsOnDate { get; set; }
}

public class BalanceSheetMetaDto
{
    public DateTime AsOnDate     { get; set; }
    public DateTime PrevAsOnDate { get; set; }
}

public class BalanceSheetRowDto
{
    public decimal  BsCode     { get; set; }
    public string   BsName     { get; set; } = string.Empty;
    public byte     BsNature   { get; set; }
    public short    PrintOrder { get; set; }
    public string?  NoteNumber { get; set; }
    public decimal? ParentCode { get; set; }
    public bool     IsMain     { get; set; }
    public bool     IsSchedule { get; set; }
    public bool     IsVertical { get; set; }
    public decimal  Amount     { get; set; }
    public decimal  PrevAmount { get; set; }
}

public class BalanceSheetResultDto
{
    public bool                     Success { get; set; }
    public string                   Message { get; set; } = string.Empty;
    public BalanceSheetMetaDto?     Meta    { get; set; }
    public List<BalanceSheetRowDto> Rows    { get; set; } = [];
}
