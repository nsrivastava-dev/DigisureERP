using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Activities;

#region PartyDto
public class PartyDto
{
    public int      PartyCode           { get; set; }
    public string   PartyName           { get; set; } = string.Empty;
    public string?  PrimaryAddress      { get; set; }
    public string?  SecondaryAddress    { get; set; }
    public string?  AcCode              { get; set; }
    public string?  City                { get; set; }
    public string?  State               { get; set; }
    public string?  TdsCode             { get; set; }
    public string?  PanNo               { get; set; }
    public string?  RegdNumber          { get; set; }
    public DateTime? RegdDate           { get; set; }
    public string?  PartyTypeCode       { get; set; }
    public bool?    IsIndividual        { get; set; }
    public bool?    IsSale              { get; set; }
    public bool?    IsPurchase          { get; set; }
    public decimal? CommRate            { get; set; }
    public string?  Grade               { get; set; }
    public bool?    IsLock              { get; set; }
    public bool?    IsSsi               { get; set; }
    public decimal? ExpRate             { get; set; }
    public decimal? IncRate             { get; set; }
    public bool?    IsFormH             { get; set; }
    public string?  GuardName           { get; set; }
    public byte?    DepClass            { get; set; }
    public string?  NomName             { get; set; }
    public DateTime? Dob                { get; set; }
    public decimal? FreightRate         { get; set; }
    public bool?    DepoTran            { get; set; }
    public string?  OldCode             { get; set; }
    public int?     StateCode           { get; set; }
    public int?     PinCode             { get; set; }
    public string?  EccNo               { get; set; }
    public bool?    IsNonCompany        { get; set; }
    public decimal? TdsRate             { get; set; }
    public string?  LstNo               { get; set; }
    public string?  CstNo               { get; set; }
    public string?  ChequeName          { get; set; }
    public string?  MailId              { get; set; }
    public string?  IfscCode            { get; set; }
    public string?  BeneficiaryAcNo     { get; set; }
    public string?  Mobile              { get; set; }
    public string?  Email               { get; set; }
    public bool?    SendSms             { get; set; }
    public string?  WctAcCode           { get; set; }
    public string?  Sac                 { get; set; }
    public decimal? GstRate             { get; set; }
    public string?  Gstin               { get; set; }
    public bool?    TurnOver10Cr        { get; set; }
    public bool?    DoubleTdsRate       { get; set; }
    public bool?    DeclarationReceived { get; set; }
    public string?  TanNo               { get; set; }
    public string?  LandLineNo          { get; set; }
}
#endregion

#region CreatePartyDto
public class CreatePartyDto
{
    public int      PartyCode           { get; set; }
    public string   PartyName           { get; set; } = string.Empty;
    public string?  PrimaryAddress      { get; set; }
    public string?  SecondaryAddress    { get; set; }
    public string?  City                { get; set; }
    public string?  State               { get; set; }
    public int?     StateCode           { get; set; }
    public int?     PinCode             { get; set; }
    public string?  RegdNumber          { get; set; }
    public DateTime? RegdDate           { get; set; }
    public string?  PanNo               { get; set; }
    public bool?    IsIndividual        { get; set; }
    public bool?    IsNonCompany        { get; set; }
    public string?  PartyTypeCode       { get; set; }
    public string?  Grade               { get; set; }
    public bool?    IsLock              { get; set; }
    public bool?    IsSsi               { get; set; }
    public string?  AcCode              { get; set; }
    public string?  TdsCode             { get; set; }
    public decimal? TdsRate             { get; set; }
    public string?  WctAcCode           { get; set; }
    public string?  BeneficiaryAcNo     { get; set; }
    public string?  IfscCode            { get; set; }
    public string?  LstNo               { get; set; }
    public string?  CstNo               { get; set; }
    public string?  Sac                 { get; set; }
    public decimal? GstRate             { get; set; }
    public string?  Gstin               { get; set; }
    public string?  Mobile              { get; set; }
    public string?  Email               { get; set; }
    public string?  LandLineNo          { get; set; }
    public bool?    SendSms             { get; set; }
}
#endregion

#region UpdatePartyDto
public class UpdatePartyDto
{
    public string   PartyName           { get; set; } = string.Empty;
    public string?  PrimaryAddress      { get; set; }
    public string?  SecondaryAddress    { get; set; }
    public string?  City                { get; set; }
    public string?  State               { get; set; }
    public int?     StateCode           { get; set; }
    public int?     PinCode             { get; set; }
    public string?  RegdNumber          { get; set; }
    public DateTime? RegdDate           { get; set; }
    public string?  PanNo               { get; set; }
    public bool?    IsIndividual        { get; set; }
    public bool?    IsNonCompany        { get; set; }
    public string?  PartyTypeCode       { get; set; }
    public string?  Grade               { get; set; }
    public bool?    IsLock              { get; set; }
    public bool?    IsSsi               { get; set; }
    public string?  AcCode              { get; set; }
    public string?  TdsCode             { get; set; }
    public decimal? TdsRate             { get; set; }
    public string?  WctAcCode           { get; set; }
    public string?  BeneficiaryAcNo     { get; set; }
    public string?  IfscCode            { get; set; }
    public string?  LstNo               { get; set; }
    public string?  CstNo               { get; set; }
    public string?  Sac                 { get; set; }
    public decimal? GstRate             { get; set; }
    public string?  Gstin               { get; set; }
    public string?  Mobile              { get; set; }
    public string?  Email               { get; set; }
    public string?  LandLineNo          { get; set; }
    public bool?    SendSms             { get; set; }
}
#endregion

#region PartyExportRow
public class PartyExportRow
{
    [Display(Name = "Code")]
    [ExportColumn(1)]
    public int PartyCode { get; set; }

    [Display(Name = "Name")]
    [ExportColumn(2)]
    public string PartyName { get; set; } = string.Empty;

    [Display(Name = "City")]
    [ExportColumn(3)]
    public string? City { get; set; }

    [Display(Name = "State")]
    [ExportColumn(4)]
    public string? State { get; set; }

    [Display(Name = "A/c Code")]
    [ExportColumn(5)]
    public string? AcCode { get; set; }

    [Display(Name = "PAN No")]
    [ExportColumn(6)]
    public string? PanNo { get; set; }

    [Display(Name = "GSTIN")]
    [ExportColumn(7)]
    public string? Gstin { get; set; }

    [Display(Name = "Mobile")]
    [ExportColumn(8)]
    public string? Mobile { get; set; }

    [Display(Name = "Email")]
    [ExportColumn(9)]
    public string? Email { get; set; }

    [Display(Name = "Is Lock")]
    [ExportColumn(10)]
    public bool? IsLock { get; set; }
}
#endregion

#region PartyLookupDto
public class PartyLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion
