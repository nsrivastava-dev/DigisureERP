namespace DigisureERP.Domain.Entities.Finance.Activities;

public class BankStatement
{
    #region Properties

    public int       BsBank           { get; set; }
    public DateTime   BsDate          { get; set; }
    public int        BsSrNo          { get; set; }
    public decimal     BsAmount       { get; set; }
    public bool       BsDbCr          { get; set; }
    public string?     BsChqNo        { get; set; }
    public int?       BsTag           { get; set; }
    public bool?      BsIntEntry      { get; set; }
    public string?     BsDescription  { get; set; }
    public string?     BsContra       { get; set; }
    public DateTime?  BsValueDt       { get; set; }
    public int?       BsContraBank    { get; set; }
    public DateTime?  BsContraDate    { get; set; }
    public byte?      BsContraSrNoTiny { get; set; }
    public int?       BsContraSrNo     { get; set; }
    public bool?      BsIntrest        { get; set; }

    #endregion
}
