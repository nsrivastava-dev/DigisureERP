namespace DigisureERP.Domain.Entities.Finance.Activities;

// == Fixed Asset Detail (Finance / Activities)
public class FixedAssetDetail
{
    #region Properties
    public int        FdCode        { get; set; }
    public DateTime    FdDate       { get; set; }
    public decimal?     FdPrdDepri  { get; set; }
    public DateTime?   FdDateFrom   { get; set; }
    public string?      FdVType     { get; set; }
    public int?        FdVNumber    { get; set; }
    public short?       FdVDataperiod { get; set; }
    #endregion
}
