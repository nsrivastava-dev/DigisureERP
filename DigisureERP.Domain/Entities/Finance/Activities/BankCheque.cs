namespace DigisureERP.Domain.Entities.Finance.Activities;

public class BankCheque
{
    #region Properties
    public int    BcBank    { get; set; }
    public string BcCheque  { get; set; } = string.Empty;
    public bool?  BcPrinted { get; set; }
    #endregion
}
