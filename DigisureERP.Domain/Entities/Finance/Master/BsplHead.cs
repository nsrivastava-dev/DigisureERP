namespace DigisureERP.Domain.Entities.Finance.Master;

public enum BsplHeadNature : byte
{
   SourceOfFunds =0,
   ApplicationOfFunds=1,
   Income=2,
   Expenditure=3,
   BeforeDepriciation=4,
   BeforeTax=5,
   AfterTax=6
}

public class BsplHead
{
    public decimal BsplHeadCode                { get; set; }
    public string? BsplHeadName                { get; set; }
    public BsplHeadNature? BsplHeadNature      { get; set; }
    public short?  BsplHeadExcelRow            { get; set; }
    public string? BsplHeadPrintNumber         { get; set; }
    public decimal? BsplHeadParentCode         { get; set; }
    public decimal? BsplHeadAmount             { get; set; }
    public decimal? BsplHeadLastYearAmount     { get; set; }
    public decimal? BsplHeadQuantity           { get; set; }
    public decimal? BsplHeadLastYearQuantity   { get; set; }
    public bool?   BsplHeadIsMain              { get; set; }
    public bool?   BsplHeadIsAdditionalPrint   { get; set; }
    public bool?   BsplHeadIsSchedule          { get; set; }
    public bool?   BsplHeadIsVerticalSchedule  { get; set; }
}
