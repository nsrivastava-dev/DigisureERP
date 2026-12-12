using System.ComponentModel.DataAnnotations;
using DigisureERP.Application.Common.Export;

namespace DigisureERP.Application.DTOs.Finance.Activities;

#region CopAccountDto
public class CopAccountDto
{
    public short  CaCop    { get; set; }
    public string CaAcCode { get; set; } = string.Empty;
}
#endregion

#region CreateCopAccountDto
public class CreateCopAccountDto
{
    public short  CaCop    { get; set; }
    public string CaAcCode { get; set; } = string.Empty;
}
#endregion

#region UpdateCopAccountDto
public class UpdateCopAccountDto
{
    public short  CaCop    { get; set; }
    public string CaAcCode { get; set; } = string.Empty;
}
#endregion

#region CopAccountExportRow
public class CopAccountExportRow
{
    [Display(Name = "COP")]
    [ExportColumn(1)]
    public short CaCop { get; set; }

    [Display(Name = "A/c")]
    [ExportColumn(2)]
    public string CaAcCode { get; set; } = string.Empty;
}
#endregion
