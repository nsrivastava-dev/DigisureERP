namespace DigisureERP.Domain.Entities.Finance.Activities;

// == Fixed Asset Addition (Finance / Activities)
public class FixedAssetAddition
{
    #region Properties
    public int         FtCode         { get; set; }
    public DateTime     FtDate        { get; set; }
    public decimal      FtValue       { get; set; }
    public decimal?     FtQty         { get; set; }
    public string?       FtNarration  { get; set; }
    public string?       FtVType      { get; set; }
    public int?         FtVNumber     { get; set; }
    public string?       FtSupplier   { get; set; }
    public int?         FtGiNo        { get; set; }
    public string?       FtBillNo     { get; set; }
    public DateTime?    FtBillDate    { get; set; }
    public short?        FtVDataperiod { get; set; }
    #endregion
}
