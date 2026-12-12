//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class LeaveRules
{
    public string LrCategory { get; set; } = string.Empty;
    public string LrLeave { get; set; } = string.Empty;
    public short LrMax { get; set; }
    public short LrInterval { get; set; }
    public bool LrWorking { get; set; }
    public bool? LrCarry { get; set; }
    public bool? LrExcess { get; set; }
    public bool? LrEncash { get; set; }
    public DateTime? LrExpDate { get; set; }
    public bool? LrCrBefore { get; set; }
    public DateTime? LrStartActive { get; set; }
    public short? LrMaxCf { get; set; }
    public string LeaveHeadName { get; set; } = string.Empty;
    public string LeaveCategoryName { get; set; } = string.Empty;
}

public class LeaveRules_Update
{
    public string LrCategory { get; set; } = string.Empty;
    public string LrLeave { get; set; } = string.Empty;
    public short LrMax { get; set; }
    public short LrInterval { get; set; }
    public bool LrWorking { get; set; }
    public bool? LrCarry { get; set; }
    public bool? LrExcess { get; set; }
    public bool? LrEncash { get; set; }
    public DateTime? LrExpDate { get; set; }
    public bool? LrCrBefore { get; set; }
    public DateTime? LrStartActive { get; set; }
    public short? LrMaxCf { get; set; }
}