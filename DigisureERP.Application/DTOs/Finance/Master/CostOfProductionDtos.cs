using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Master;

#region CostOfProductionExportRow
public class CostOfProductionExportRow
{
    [Display(Name = "Code")]
    [ExportColumn(1)]
    public short CostOfProductionCode { get; set; }

    [Display(Name = "Name")]
    [ExportColumn(2)]
    public string? CostOfProductionName { get; set; }

    [Display(Name = "Consider For COP")]
    [ExportColumn(3)]
    public bool? CostOfProductionConsiderForCop { get; set; }
}
#endregion

#region CostOfProductionDto
// == Added By Jaya on 09.07.2026
public class CostOfProductionDto
{
    public short CostOfProductionCode { get; set; }
    public string? CostOfProductionName { get; set; }
    public bool? CostOfProductionConsiderForCop { get; set; }
}
#endregion

#region CreateCostOfProductionDto
// == Added By Jaya on 09.07.2026
public class CreateCostOfProductionDto
{
    public short CostOfProductionCode { get; set; }
    public string? CostOfProductionName { get; set; }
    public bool? CostOfProductionConsiderForCop { get; set; }
}
#endregion

#region UpdateCostOfProductionDto
// == Added By Jaya on 09.07.2026
public class UpdateCostOfProductionDto
{
    public short CostOfProductionCode { get; set; }
    public string? CostOfProductionName { get; set; }
    public bool? CostOfProductionConsiderForCop { get; set; }
}
#endregion

#region CostOfProductionLookupDto
public class CostOfProductionLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion
