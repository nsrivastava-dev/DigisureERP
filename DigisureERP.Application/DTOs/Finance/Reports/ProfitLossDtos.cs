namespace DigisureERP.Application.DTOs.Finance.Reports;

public class ProfitLossRequestDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public DateTime? PrevFromDate { get; set; }
    public DateTime? PrevToDate { get; set; }
}

public class ProfitLossMetaDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public DateTime PrevFromDate { get; set; }
    public DateTime PrevToDate { get; set; }
}

public class ProfitLossRowDto
{
    public decimal BsCode { get; set; }
    public string BsName { get; set; } = string.Empty;
    public byte BsNature { get; set; }
    public short PrintOrder { get; set; }
    public string? NoteNumber { get; set; }
    public decimal? ParentCode { get; set; }
    public bool IsMain { get; set; }
    public bool IsSchedule { get; set; }
    public bool IsVertical { get; set; }
    public decimal Amount { get; set; }
    public decimal PrevAmount { get; set; }
}

public class ProfitLossResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public ProfitLossMetaDto? Meta { get; set; }
    public List<ProfitLossRowDto> Rows { get; set; } = new();
}
