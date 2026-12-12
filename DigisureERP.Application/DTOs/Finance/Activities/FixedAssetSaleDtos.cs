using System.ComponentModel.DataAnnotations;
using DigisureERP.Application.Common.Export;

namespace DigisureERP.Application.DTOs.Finance.Activities;

#region FixedAssetSaleDto
public class FixedAssetSaleDto
{
    public int         FsCode          { get; set; }
    public DateTime     FsDate         { get; set; }
    public decimal      FsOrgValue     { get; set; }
    public decimal      FsSaleValue    { get; set; }
    public decimal      FsProfit       { get; set; }
    public decimal      FsDepreOnOrg   { get; set; }
    public DateTime?    FsOrgDepreDate { get; set; }
    public decimal?     FsQty          { get; set; }
    public string?       FsNarration   { get; set; }
    public short?        FsVDataperiod { get; set; }
    public string?       FsVType       { get; set; }
    public int?         FsVNumber      { get; set; }
    public short?        FsPacks       { get; set; }
    public int?         FsGatepass     { get; set; }
    public string?       FsTransporter { get; set; }
    public string?       FsTruck       { get; set; }
    public string?       FsBilty       { get; set; }
    public decimal?     FsSalesTax     { get; set; }
    public int?         FsParty        { get; set; }
}
#endregion

#region CreateFixedAssetSaleDto
public class CreateFixedAssetSaleDto
{
    public int         FsCode          { get; set; }
    public DateTime     FsDate         { get; set; }
    public decimal      FsOrgValue     { get; set; }
    public decimal      FsSaleValue    { get; set; }
    public decimal      FsProfit       { get; set; }
    public decimal      FsDepreOnOrg   { get; set; }
    public DateTime?    FsOrgDepreDate { get; set; }
    public decimal?     FsQty          { get; set; }
    public string?       FsNarration   { get; set; }
    public short?        FsVDataperiod { get; set; }
    public string?       FsVType       { get; set; }
    public int?         FsVNumber      { get; set; }
    public short?        FsPacks       { get; set; }
    public int?         FsGatepass     { get; set; }
    public string?       FsTransporter { get; set; }
    public string?       FsTruck       { get; set; }
    public string?       FsBilty       { get; set; }
    public decimal?     FsSalesTax     { get; set; }
    public int?         FsParty        { get; set; }
}
#endregion

#region UpdateFixedAssetSaleDto
public class UpdateFixedAssetSaleDto
{
    public decimal      FsOrgValue     { get; set; }
    public decimal      FsSaleValue    { get; set; }
    public decimal      FsProfit       { get; set; }
    public decimal      FsDepreOnOrg   { get; set; }
    public DateTime?    FsOrgDepreDate { get; set; }
    public decimal?     FsQty          { get; set; }
    public string?       FsNarration   { get; set; }
    public short?        FsVDataperiod { get; set; }
    public string?       FsVType       { get; set; }
    public int?         FsVNumber      { get; set; }
    public short?        FsPacks       { get; set; }
    public int?         FsGatepass     { get; set; }
    public string?       FsTransporter { get; set; }
    public string?       FsTruck       { get; set; }
    public string?       FsBilty       { get; set; }
    public decimal?     FsSalesTax     { get; set; }
    public int?         FsParty        { get; set; }
}
#endregion

#region FixedAssetSaleExportRow
public class FixedAssetSaleExportRow
{
    [Display(Name = "Fixed Asset")]
    [ExportColumn(1)]
    public int FsCode { get; set; }

    [Display(Name = "Date")]
    [ExportColumn(2)]
    public DateTime FsDate { get; set; }

    [Display(Name = "Original Val.")]
    [ExportColumn(3)]
    public decimal FsOrgValue { get; set; }

    [Display(Name = "Sale Value")]
    [ExportColumn(4)]
    public decimal FsSaleValue { get; set; }

    [Display(Name = "Profit")]
    [ExportColumn(5)]
    public decimal FsProfit { get; set; }

    [Display(Name = "Quantity")]
    [ExportColumn(6)]
    public decimal? FsQty { get; set; }

    [Display(Name = "Vch. Type")]
    [ExportColumn(7)]
    public string? FsVType { get; set; }

    [Display(Name = "Vch. No.")]
    [ExportColumn(8)]
    public int? FsVNumber { get; set; }

    [Display(Name = "V DP")]
    [ExportColumn(9)]
    public short? FsVDataperiod { get; set; }

    [Display(Name = "Narration")]
    [ExportColumn(10)]
    public string? FsNarration { get; set; }

    [Display(Name = "Depre On Orig.Value")]
    [ExportColumn(11)]
    public decimal FsDepreOnOrg { get; set; }

    [Display(Name = "Depre.Date")]
    [ExportColumn(12)]
    public DateTime? FsOrgDepreDate { get; set; }

    [Display(Name = "Party")]
    [ExportColumn(13)]
    public int? FsParty { get; set; }

    [Display(Name = "Sales Tax")]
    [ExportColumn(14)]
    public decimal? FsSalesTax { get; set; }

    [Display(Name = "Packs")]
    [ExportColumn(15)]
    public short? FsPacks { get; set; }

    [Display(Name = "Gate Pass")]
    [ExportColumn(16)]
    public int? FsGatepass { get; set; }

    [Display(Name = "Truck No.")]
    [ExportColumn(17)]
    public string? FsTruck { get; set; }

    [Display(Name = "Transporter")]
    [ExportColumn(18)]
    public string? FsTransporter { get; set; }

    [Display(Name = "Bilty")]
    [ExportColumn(19)]
    public string? FsBilty { get; set; }
}
#endregion
