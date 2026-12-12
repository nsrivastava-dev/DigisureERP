namespace DigisureERP.Application.DTOs.Sales.Master;

#region BankDto
// == Added By Akash on 24.06.2026
public class BankDto
{
    public int BankCode { get; set; }
    public string? BankName { get; set; }
    public bool? BankLock { get; set; }
}
#endregion

#region CreateBankDto
// == Added By Akash on 24.06.2026
public class CreateBankDto
{
    public int BankCode { get; set; }
    public string? BankName { get; set; }
    public bool? BankLock { get; set; }
}
#endregion

#region UpdateAccountBankDto
// == Added By Akash on 24.06.2026
public class UpdateBankDto
{
    public int BankCode { get; set; }
    public string? BankName { get; set; }
    public bool? BankLock { get; set; }
}
#endregion