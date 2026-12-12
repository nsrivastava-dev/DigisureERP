namespace DigisureERP.Domain.Entities.Finance.Master;

// ── MAIN COST HEAD ────────────────────────────────────────────
public class MainCostHead
{
    public string  MainCostHeadCode     { get; set; } = string.Empty;
    public string? MainCostHeadName     { get; set; }
    public string? MainCostHeadLongName { get; set; }
    public string? MainCostHeadOldCode  { get; set; }
}

// ── DETAIL COST HEAD ──────────────────────────────────────────
public class DetailCostHead
{
    public string  DetailCostHeadCode { get; set; } = string.Empty;
    public string? DetailCostHeadName { get; set; }
    public string? DetailCostMainHead { get; set; }
    public string? DetailCostLongName { get; set; }
    public string? DetailCostOldCode  { get; set; }
}

// ── COST CENTRE ───────────────────────────────────────────────
public class CostCentre
{
    public string  CostCentreDetailHead { get; set; } = string.Empty;
    public short   CostCentreCode       { get; set; }
    public string? CostCentreName       { get; set; }
    public bool    CostCentreLock       { get; set; }
    public string? CostCentreLongName   { get; set; }
    public string? CostCentreOldCode    { get; set; }
    public bool?   CostCentreCost       { get; set; }
    public bool    CostCentreAllocable  { get; set; }
    public string? CostCentreSheetName  { get; set; }
    public string? CostCentreDrCellName { get; set; }
    public string? CostCentreCrCellName { get; set; }
}
