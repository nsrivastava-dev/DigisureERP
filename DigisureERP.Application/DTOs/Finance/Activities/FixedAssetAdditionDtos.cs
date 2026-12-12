using System.ComponentModel.DataAnnotations;
using DigisureERP.Application.Common.Export;

namespace DigisureERP.Application.DTOs.Finance.Activities;

#region FixedAssetAdditionDto
public class FixedAssetAdditionDto
{
    public int         FtCode         { get; set; }
    public DateTime     FtDate        { get; set; }
    public decimal      FtValue       { get; set; }
    public decimal?     FtQty         { get; set; }
    public string?       FtNarration  { get; set; }
    public string?       FtVType      { get; set; }
    public int?         FtVNumber     { get; set; }
    public string?       FtSupplier   { get; set; }
    public int?         FtGiNo        { get; set; }
    public string?       FtBillNo     { get; set; }
    public DateTime?    FtBillDate    { get; set; }
    public short?        FtVDataperiod { get; set; }
}
#endregion

#region CreateFixedAssetAdditionDto
public class CreateFixedAssetAdditionDto
{
    public int           FtCode         { get; set; }
    public DateTime      FtDate        { get; set; }
    public decimal       FtValue       { get; set; }
    public decimal?      FtQty         { get; set; }
    public string?       FtNarration  { get; set; }
    public string?       FtVType      { get; set; }
    public int?          FtVNumber     { get; set; }
    public string?       FtSupplier   { get; set; }
    public int?          FtGiNo        { get; set; }
    public string?       FtBillNo     { get; set; }
    public DateTime?     FtBillDate    { get; set; }
    public short?        FtVDataperiod { get; set; }
}
#endregion

#region UpdateFixedAssetAdditionDto
public class UpdateFixedAssetAdditionDto
{
    public decimal      FtValue       { get; set; }
    public decimal?     FtQty         { get; set; }
    public string?      FtNarration  { get; set; }
    public string?      FtVType      { get; set; }
    public int?         FtVNumber     { get; set; }
    public string?      FtSupplier   { get; set; }
    public int?         FtGiNo        { get; set; }
    public string?      FtBillNo     { get; set; }
    public DateTime?    FtBillDate    { get; set; }
    public short?       FtVDataperiod { get; set; }
}
#endregion

#region FixedAssetAdditionExportRow
public class FixedAssetAdditionExportRow
{
    [Display(Name = "Fixed Asset")]
    [ExportColumn(1)]
    public int FtCode { get; set; }

    [Display(Name = "Date")]
    [ExportColumn(2)]
    public DateTime FtDate { get; set; }

    [Display(Name = "Value")]
    [ExportColumn(3)]
    public decimal FtValue { get; set; }

    [Display(Name = "Quantity")]
    [ExportColumn(4)]
    public decimal? FtQty { get; set; }

    [Display(Name = "Vch Type")]
    [ExportColumn(5)]
    public string? FtVType { get; set; }

    [Display(Name = "Vch Number")]
    [ExportColumn(6)]
    public int? FtVNumber { get; set; }

    [Display(Name = "Narration")]
    [ExportColumn(7)]
    public string? FtNarration { get; set; }

    [Display(Name = "Supplier")]
    [ExportColumn(8)]
    public string? FtSupplier { get; set; }

    [Display(Name = "Gi NO")]
    [ExportColumn(9)]
    public int? FtGiNo { get; set; }

    [Display(Name = "Bill No")]
    [ExportColumn(10)]
    public string? FtBillNo { get; set; }

    [Display(Name = "Bill Date")]
    [ExportColumn(11)]
    public DateTime? FtBillDate { get; set; }
}
#endregion
