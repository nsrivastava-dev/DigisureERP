using DigisureERP.Domain.Entities.Finance.Master;
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Master;

// == Added By Jaya on 08.07.2026 BSPL Heads

#region BsplHeadExportRow
public class BsplHeadExportRow
{
    [Display(Name = "Code")]
    [ExportColumn(1)]
    public decimal BsplHeadCode { get; set; }

    [Display(Name = "Name")]
    [ExportColumn(2)]
    public string? BsplHeadName { get; set; }

    [Display(Name = "Nature")]
    [ExportColumn(3)]
    public string? BsplHeadNature { get; set; }

    [Display(Name = "Parent Code")]
    [ExportColumn(4)]
    public decimal? BsplHeadParentCode { get; set; }

    [Display(Name = "Amount")]
    [ExportColumn(5)]
    public decimal? BsplHeadAmount { get; set; }

    [Display(Name = "Last Yr Amount")]
    [ExportColumn(6)]
    public decimal? BsplHeadLastYearAmount { get; set; }

    [Display(Name = "Quantity")]
    [ExportColumn(7)]
    public decimal? BsplHeadQuantity { get; set; }

    [Display(Name = "Last Yr Qty")]
    [ExportColumn(8)]
    public decimal? BsplHeadLastYearQuantity { get; set; }
}
#endregion

#region BsplHeadDto
public class BsplHeadDto
{
    public decimal BsplHeadCode { get; set; }
    public string? BsplHeadName { get; set; }
    public BsplHeadNature? BsplHeadNature { get; set; }
    public short? BsplHeadExcelRow { get; set; }
    public string? BsplHeadPrintNumber { get; set; }
    public decimal? BsplHeadParentCode { get; set; }
    public decimal? BsplHeadAmount { get; set; }
    public decimal? BsplHeadLastYearAmount { get; set; }
    public decimal? BsplHeadQuantity { get; set; }
    public decimal? BsplHeadLastYearQuantity { get; set; }
    public bool? BsplHeadIsMain { get; set; }
    public bool? BsplHeadIsAdditionalPrint { get; set; }
    public bool? BsplHeadIsSchedule { get; set; }
    public bool? BsplHeadIsVerticalSchedule { get; set; }
}
#endregion

#region CreateBsplHeadDto
public class CreateBsplHeadDto
{
    public decimal BsplHeadCode { get; set; }
    public string? BsplHeadName { get; set; }
    public BsplHeadNature? BsplHeadNature { get; set; }
    public short? BsplHeadExcelRow { get; set; }
    public string? BsplHeadPrintNumber { get; set; }
    public decimal? BsplHeadParentCode { get; set; }
    public decimal? BsplHeadAmount { get; set; }
    public decimal? BsplHeadLastYearAmount { get; set; }
    public decimal? BsplHeadQuantity { get; set; }
    public decimal? BsplHeadLastYearQuantity { get; set; }
    public bool? BsplHeadIsMain { get; set; }
    public bool? BsplHeadIsAdditionalPrint { get; set; }
    public bool? BsplHeadIsSchedule { get; set; }
    public bool? BsplHeadIsVerticalSchedule { get; set; }
}
#endregion

#region UpdateBsplHeadDto
public class UpdateBsplHeadDto
{
    public string? BsplHeadName { get; set; }
    public BsplHeadNature? BsplHeadNature { get; set; }
    public short? BsplHeadExcelRow { get; set; }
    public string? BsplHeadPrintNumber { get; set; }
    public decimal? BsplHeadParentCode { get; set; }
    public decimal? BsplHeadAmount { get; set; }
    public decimal? BsplHeadLastYearAmount { get; set; }
    public decimal? BsplHeadQuantity { get; set; }
    public decimal? BsplHeadLastYearQuantity { get; set; }
    public bool? BsplHeadIsMain { get; set; }
    public bool? BsplHeadIsAdditionalPrint { get; set; }
    public bool? BsplHeadIsSchedule { get; set; }
    public bool? BsplHeadIsVerticalSchedule { get; set; }
}
#endregion

#region BsplHeadLookupDto
public class BsplHeadLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion
