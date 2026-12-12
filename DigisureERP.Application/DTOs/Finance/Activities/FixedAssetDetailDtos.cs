using System.ComponentModel.DataAnnotations;
using DigisureERP.Application.Common.Export;

namespace DigisureERP.Application.DTOs.Finance.Activities;

#region FixedAssetDetailDto
public class FixedAssetDetailDto
{
    public int        FdCode        { get; set; }
    public DateTime    FdDate       { get; set; }
    public decimal?     FdPrdDepri  { get; set; }
    public DateTime?   FdDateFrom   { get; set; }
    public string?      FdVType     { get; set; }
    public int?        FdVNumber    { get; set; }
    public short?       FdVDataperiod { get; set; }
}
#endregion

#region CreateFixedAssetDetailDto
public class CreateFixedAssetDetailDto
{
    public int        FdCode        { get; set; }
    public DateTime    FdDate       { get; set; }
    public decimal?     FdPrdDepri  { get; set; }
    public DateTime?   FdDateFrom   { get; set; }
    public string?      FdVType     { get; set; }
    public int?        FdVNumber    { get; set; }
    public short?       FdVDataperiod { get; set; }
}
#endregion

#region UpdateFixedAssetDetailDto
public class UpdateFixedAssetDetailDto
{
    public decimal?     FdPrdDepri  { get; set; }
    public DateTime?   FdDateFrom   { get; set; }
    public string?      FdVType     { get; set; }
    public int?        FdVNumber    { get; set; }
    public short?       FdVDataperiod { get; set; }
}
#endregion

#region FixedAssetDetailExportRow
public class FixedAssetDetailExportRow
{
    [Display(Name = "Fixed Asset")]
    [ExportColumn(1)]
    public int FdCode { get; set; }

    [Display(Name = "Date")]
    [ExportColumn(2)]
    public DateTime FdDate { get; set; }

    [Display(Name = "Period Depri.")]
    [ExportColumn(3)]
    public decimal? FdPrdDepri { get; set; }

    [Display(Name = "Dt FromCal.")]
    [ExportColumn(4)]
    public DateTime? FdDateFrom { get; set; }

    [Display(Name = "Vch. Type")]
    [ExportColumn(5)]
    public string? FdVType { get; set; }

    [Display(Name = "Vch. No.")]
    [ExportColumn(6)]
    public int? FdVNumber { get; set; }
}
#endregion
