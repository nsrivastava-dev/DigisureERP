namespace DigisureERP.Domain.Entities.Finance.Master;

// == Added By Jaya on 09.07.2026
public class Ledger
{
    #region Properties

    public string  LedgerCode       { get; set; } = string.Empty;
    public string? LedgerName       { get; set; }
    public string? LedgerAcCode     { get; set; }
    public decimal? LedgerDbBsplHead { get; set; }
    public decimal? LedgerCrBsplHead { get; set; }

    #endregion
}

// == Added By Jaya on 09.07.2026
public class AccountLookup
{
    #region Properties

    public string  AccountCode { get; set; } = string.Empty;
    public string? AccountName { get; set; }

    #endregion
}
