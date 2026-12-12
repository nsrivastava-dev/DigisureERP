using System.ComponentModel.DataAnnotations;
using DigisureERP.Application.Common.Export;

namespace DigisureERP.Application.DTOs.Finance.Activities;

#region BankChequeDto
public class BankChequeDto
{
    public int    BcBank    { get; set; }
    public string BcCheque  { get; set; } = string.Empty;
    public bool?  BcPrinted { get; set; }
}
#endregion

#region CreateBankChequeDto
public class CreateBankChequeDto
{
    public int    BcBank    { get; set; }
    public string BcCheque  { get; set; } = string.Empty;
    public bool?  BcPrinted { get; set; }
}
#endregion

#region UpdateBankChequeDto
public class UpdateBankChequeDto
{
    public bool? BcPrinted { get; set; }
}
#endregion

#region BankChequeExportRow
public class BankChequeExportRow
{
    [Display(Name = "Bank")]
    [ExportColumn(1)]
    public int BcBank { get; set; }

    [Display(Name = "Cheque No.")]
    [ExportColumn(2)]
    public string BcCheque { get; set; } = string.Empty;

    [Display(Name = "Printed")]
    [ExportColumn(3)]
    public bool? BcPrinted { get; set; }
}
#endregion
