namespace DigisureERP.Application.DTOs.Finance.Master;

public class TrialGroupDto
{
    public string   GroupCode       { get; set; } = string.Empty;
    public string?  GroupName       { get; set; }
    public byte     GroupLevel      { get; set; }
    public string?  ParentGroupCode { get; set; }
    public bool     IsLastLevel     { get; set; }
    public string?  StatementType   { get; set; }
    public int?     DisplayOrder    { get; set; }
    public decimal? BsplHeadCode    { get; set; }
    public int      AccountCount    { get; set; }
}

public class CreateTrialGroupDto
{
    public string  GroupCode       { get; set; } = string.Empty;
    public string? GroupName       { get; set; }
    public string  ParentGroupCode { get; set; } = string.Empty;
    public bool    IsLastLevel     { get; set; }
    public int?    DisplayOrder    { get; set; }
}

public class UpdateTrialGroupDto
{
    public string?  GroupName    { get; set; }
    public int?     DisplayOrder { get; set; }
    public decimal? BsplHeadCode { get; set; }
}
