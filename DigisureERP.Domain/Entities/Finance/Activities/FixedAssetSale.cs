namespace DigisureERP.Domain.Entities.Finance.Activities;

// == Fixed Asset Sale (Finance / Activities)
public class FixedAssetSale
{
    #region Properties
    public int         FsCode          { get; set; }
    public DateTime     FsDate         { get; set; }
    public decimal      FsOrgValue     { get; set; }
    public decimal      FsSaleValue    { get; set; }
    public decimal      FsProfit       { get; set; }
    public decimal      FsDepreOnOrg   { get; set; }
    public DateTime?    FsOrgDepreDate { get; set; }
    public decimal?     FsQty          { get; set; }
    public string?       FsNarration   { get; set; }
    public short?        FsVDataperiod { get; set; }
    public string?       FsVType       { get; set; }
    public int?         FsVNumber      { get; set; }
    public short?        FsPacks       { get; set; }
    public int?         FsGatepass     { get; set; }
    public string?       FsTransporter { get; set; }
    public string?       FsTruck       { get; set; }
    public string?       FsBilty       { get; set; }
    public decimal?     FsSalesTax     { get; set; }
    public int?         FsParty        { get; set; }
    #endregion
}
