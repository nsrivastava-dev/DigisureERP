using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Master;

#region AccountTypeExportRow
public class AccountTypeExportRow
{
    [Display(Name = "Code")]
    [ExportColumn(1)]
    public short AccountTypeCode { get; set; }

    [Display(Name = "Name")]
    [ExportColumn(2)]
    public string? AccountTypeName { get; set; }
}
#endregion

#region AccountTypeDto
// == Added By Jaya on 09.07.2026
public class AccountTypeDto
{
    public short AccountTypeCode { get; set; }
    public string? AccountTypeName { get; set; }
}
#endregion

#region CreateAccountTypeDto
// == Added By Jaya on 09.07.2026
public class CreateAccountTypeDto
{
    public short AccountTypeCode { get; set; }
    public string? AccountTypeName { get; set; }
}
#endregion

#region UpdateAccountTypeDto
// == Added By Jaya on 09.07.2026
public class UpdateAccountTypeDto
{
    public short AccountTypeCode { get; set; }
    public string? AccountTypeName { get; set; }
}
#endregion

#region AccountTypeLookupDto
public class AccountTypeLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion
