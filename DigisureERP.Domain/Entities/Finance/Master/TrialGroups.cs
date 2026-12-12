//==============================Domain@Entities===============================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Finance.Master;
public class TrialGroups
{
    public string GroupCode { get; set; } = string.Empty;
    public string? GroupName { get; set; }
    public byte? GroupLevel { get; set; }
    public string? ParentGroupCode { get; set; }
    public bool? IsLastLevel { get; set; }
    public string? StatementType { get; set; }
    public int? DisplayOrder { get; set; }
    public int     AccountCount { get; set; }
    public decimal? BsplHeadCode { get; set; }
}
