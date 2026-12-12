using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Master;

#region LedgerExportRow
public class LedgerExportRow
{
    [Display(Name = "Ledger Code")]
    [ExportColumn(1)]
    public string LedgerCode { get; set; } = string.Empty;

    [Display(Name = "Ledger Name")]
    [ExportColumn(2)]
    public string? LedgerName { get; set; }

    [Display(Name = "A/c Code")]
    [ExportColumn(3)]
    public string? LedgerAcCode { get; set; }

    [Display(Name = "Db BSPL Head")]
    [ExportColumn(4)]
    public decimal? LedgerDbBsplHead { get; set; }

    [Display(Name = "Cr BSPL Head")]
    [ExportColumn(5)]
    public decimal? LedgerCrBsplHead { get; set; }
}
#endregion

#region LedgerDto
// == Added By Jaya on 09.07.2026
public class LedgerDto
{
    public string  LedgerCode       { get; set; } = string.Empty;
    public string? LedgerName       { get; set; }
    public string? LedgerAcCode     { get; set; }
    public decimal? LedgerDbBsplHead { get; set; }
    public decimal? LedgerCrBsplHead { get; set; }
}
#endregion

#region CreateLedgerDto
// == Added By Jaya on 09.07.2026
public class CreateLedgerDto
{
    public string  LedgerCode       { get; set; } = string.Empty;
    public string? LedgerName       { get; set; }
    public string? LedgerAcCode     { get; set; }
    public decimal? LedgerDbBsplHead { get; set; }
    public decimal? LedgerCrBsplHead { get; set; }
}
#endregion

#region UpdateLedgerDto
// == Added By Jaya on 09.07.2026
public class UpdateLedgerDto
{
    public string? LedgerName       { get; set; }
    public string? LedgerAcCode     { get; set; }
    public decimal? LedgerDbBsplHead { get; set; }
    public decimal? LedgerCrBsplHead { get; set; }
}
#endregion

#region AccountLookupDto
// == Added By Jaya on 09.07.2026
// NOTE: read-only projection of Finance.ACCOUNTS used to populate the "GL A/c"
// dropdown on the Ledger form — there is no Accounts CRUD module yet, so this
// DTO is scoped to Ledger's own lookup endpoint only.
public class AccountLookupDto
{
    public string AccountCode { get; set; } = string.Empty;
    public string? AccountName { get; set; }
}
#endregion

#region LedgerLookupDto
public class LedgerLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion
