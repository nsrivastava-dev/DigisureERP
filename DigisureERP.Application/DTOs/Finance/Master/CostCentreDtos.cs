using System.ComponentModel.DataAnnotations;
using DigisureERP.Application.Common.Export;

namespace DigisureERP.Application.DTOs.Finance.Master;


// == Added By Jaya on 24.06.2026 Main Cost Head

#region MainCostHeadDto
public class MainCostHeadDto
{
    public string  MainCostHeadCode     { get; set; } = string.Empty;
    public string? MainCostHeadName     { get; set; }
    public string? MainCostHeadLongName { get; set; }
    public string? MainCostHeadOldCode  { get; set; }
}
#endregion

#region CreateMainCostHeadDto
public class CreateMainCostHeadDto
{
    public string  MainCostHeadCode     { get; set; } = string.Empty;
    public string? MainCostHeadName     { get; set; }
    public string? MainCostHeadLongName { get; set; }
    public string? MainCostHeadOldCode  { get; set; }
}
#endregion

#region UpdateMainCostHeadDto
public class UpdateMainCostHeadDto
{
    public string? MainCostHeadName     { get; set; }
    public string? MainCostHeadLongName { get; set; }
    public string? MainCostHeadOldCode  { get; set; }
}
#endregion

// == Added By Jaya on 24.06.2026 Detail Cost Head

#region DetailCostHeadDto
public class DetailCostHeadDto
{
    public string  DetailCostHeadCode { get; set; } = string.Empty;
    public string? DetailCostHeadName { get; set; }
    public string? DetailCostMainHead { get; set; }
    public string? DetailCostLongName { get; set; }
    public string? DetailCostOldCode  { get; set; }
}
#endregion

#region CreateDetailCostHeadDto
public class CreateDetailCostHeadDto
{
    public string  DetailCostHeadCode { get; set; } = string.Empty;
    public string? DetailCostHeadName { get; set; }
    public string? DetailCostMainHead { get; set; }
    public string? DetailCostLongName { get; set; }
    public string? DetailCostOldCode  { get; set; }
}
#endregion

#region UpdateDetailCostHeadDto
public class UpdateDetailCostHeadDto
{
    public string? DetailCostHeadName { get; set; }
    public string? DetailCostMainHead { get; set; }
    public string? DetailCostLongName { get; set; }
    public string? DetailCostOldCode  { get; set; }
}
#endregion


// == Added By Jaya on 24.06.2026 Cost Centre 

#region CostCentreDto
public class CostCentreDto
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
#endregion

#region CreateCostCentreDto
public class CreateCostCentreDto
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
#endregion

#region UpdateCostCentreDto
public class UpdateCostCentreDto
{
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
#endregion

#region DetailCostHeadLookupDto
public class DetailCostHeadLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region MainCostHeadExportRow
public class MainCostHeadExportRow
{
    [Display(Name = "Code")]
    [ExportColumn(1)]
    public string MainCostHeadCode { get; set; } = string.Empty;

    [Display(Name = "Name")]
    [ExportColumn(2)]
    public string? MainCostHeadName { get; set; }

    [Display(Name = "Long Name")]
    [ExportColumn(3)]
    public string? MainCostHeadLongName { get; set; }

    [Display(Name = "Old Code")]
    [ExportColumn(4)]
    public string? MainCostHeadOldCode { get; set; }
}
#endregion

#region DetailCostHeadExportRow
public class DetailCostHeadExportRow
{
    [Display(Name = "Code")]
    [ExportColumn(1)]
    public string DetailCostHeadCode { get; set; } = string.Empty;

    [Display(Name = "Name")]
    [ExportColumn(2)]
    public string? DetailCostHeadName { get; set; }

    [Display(Name = "Main Head")]
    [ExportColumn(3)]
    public string? DetailCostMainHead { get; set; }

    [Display(Name = "Long Name")]
    [ExportColumn(4)]
    public string? DetailCostLongName { get; set; }

    [Display(Name = "Old Code")]
    [ExportColumn(5)]
    public string? DetailCostOldCode { get; set; }
}
#endregion

#region CostCentreExportRow
public class CostCentreExportRow
{
    [Display(Name = "Detail Head")]
    [ExportColumn(1)]
    public string CostCentreDetailHead { get; set; } = string.Empty;

    [Display(Name = "Code")]
    [ExportColumn(2)]
    public short CostCentreCode { get; set; }

    [Display(Name = "Name")]
    [ExportColumn(3)]
    public string? CostCentreName { get; set; }

    [Display(Name = "Long Name")]
    [ExportColumn(4)]
    public string? CostCentreLongName { get; set; }

    [Display(Name = "Old Code")]
    [ExportColumn(5)]
    public string? CostCentreOldCode { get; set; }

    [Display(Name = "Dr Cell")]
    [ExportColumn(6)]
    public string? CostCentreDrCellName { get; set; }

    [Display(Name = "Cr Cell")]
    [ExportColumn(7)]
    public string? CostCentreCrCellName { get; set; }

    [Display(Name = "Sheet Name")]
    [ExportColumn(8)]
    public string? CostCentreSheetName { get; set; }

    [Display(Name = "Locked")]
    [ExportColumn(9)]
    public bool CostCentreLock { get; set; }

    [Display(Name = "Cost")]
    [ExportColumn(10)]
    public bool? CostCentreCost { get; set; }

    [Display(Name = "Allocable")]
    [ExportColumn(11)]
    public bool CostCentreAllocable { get; set; }
}
#endregion
