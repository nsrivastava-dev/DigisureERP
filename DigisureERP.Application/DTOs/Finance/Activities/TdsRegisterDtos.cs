using System.ComponentModel.DataAnnotations;
using DigisureERP.Application.Common.Export;

namespace DigisureERP.Application.DTOs.Finance.Activities;

#region TdsRegisterDto
public class TdsRegisterDto
{
    public DateTime  TrDate               { get; set; }
    public int        TrSrNo              { get; set; }
    public int        TrParty             { get; set; }
    public string      TrTdsCode          { get; set; } = string.Empty;
    public string?      TrTruck           { get; set; }
    public string?      TrGrNo            { get; set; }
    public decimal?     TrBillAmount      { get; set; }
    public decimal?     TrTdsAmount       { get; set; }
    public short?       TrVdDataperiod    { get; set; }
    public string?      TrVdType          { get; set; }
    public int?        TrVdNumber         { get; set; }
    public int?        TrVdSrNo           { get; set; }
    public string?      TrChalanNo        { get; set; }
    public DateTime?   TrChalanDate       { get; set; }
    public bool?       TrForm16Print      { get; set; }
    public bool?       TrReturnPrint      { get; set; }
    public bool?       TrDeposited        { get; set; }
    public short?       TrChalanVDataperiod  { get; set; }
    public string?      TrChalanVType     { get; set; }
    public int?        TrChalanVNumber    { get; set; }
    public short?       TrReturnVdDataperiod { get; set; }
    public string?      TrReturnVdType    { get; set; }
    public int?        TrReturnVdNumber   { get; set; }
    public int?        TrReturnVdSrNo     { get; set; }
    public string?      TrAccount         { get; set; }
    public string?      TrDebitCcDetail   { get; set; }
    public short?       TrDebitCcCode     { get; set; }
    public DateTime?   TrPaymentDate      { get; set; }
    public string?      TrQuarter         { get; set; }
    public string?      TrAckno           { get; set; }
    public int?        TrCertificateNo    { get; set; }
}
#endregion

#region CreateTdsRegisterDto
public class CreateTdsRegisterDto
{
    public DateTime  TrDate               { get; set; }
    public int        TrSrNo              { get; set; }
    public int        TrParty             { get; set; }
    public string      TrTdsCode          { get; set; } = string.Empty;
    public string?      TrTruck           { get; set; }
    public string?      TrGrNo            { get; set; }
    public decimal?     TrBillAmount      { get; set; }
    public decimal?     TrTdsAmount       { get; set; }
    public short?       TrVdDataperiod    { get; set; }
    public string?      TrVdType          { get; set; }
    public int?        TrVdNumber         { get; set; }
    public int?        TrVdSrNo           { get; set; }
    public string?      TrChalanNo        { get; set; }
    public DateTime?   TrChalanDate       { get; set; }
    public bool?       TrForm16Print      { get; set; }
    public bool?       TrReturnPrint      { get; set; }
    public bool?       TrDeposited        { get; set; }
    public short?       TrChalanVDataperiod  { get; set; }
    public string?      TrChalanVType     { get; set; }
    public int?        TrChalanVNumber    { get; set; }
    public short?       TrReturnVdDataperiod { get; set; }
    public string?      TrReturnVdType    { get; set; }
    public int?        TrReturnVdNumber   { get; set; }
    public int?        TrReturnVdSrNo     { get; set; }
    public string?      TrAccount         { get; set; }
    public string?      TrDebitCcDetail   { get; set; }
    public short?       TrDebitCcCode     { get; set; }
    public DateTime?   TrPaymentDate      { get; set; }
    public string?      TrQuarter         { get; set; }
    public string?      TrAckno           { get; set; }
    public int?        TrCertificateNo    { get; set; }
}
#endregion

#region UpdateTdsRegisterDto
public class UpdateTdsRegisterDto
{
    public int        TrParty             { get; set; }
    public string      TrTdsCode          { get; set; } = string.Empty;
    public string?      TrTruck           { get; set; }
    public string?      TrGrNo            { get; set; }
    public decimal?     TrBillAmount      { get; set; }
    public decimal?     TrTdsAmount       { get; set; }
    public short?       TrVdDataperiod    { get; set; }
    public string?      TrVdType          { get; set; }
    public int?        TrVdNumber         { get; set; }
    public int?        TrVdSrNo           { get; set; }
    public string?      TrChalanNo        { get; set; }
    public DateTime?   TrChalanDate       { get; set; }
    public bool?       TrForm16Print      { get; set; }
    public bool?       TrReturnPrint      { get; set; }
    public bool?       TrDeposited        { get; set; }
    public short?       TrChalanVDataperiod  { get; set; }
    public string?      TrChalanVType     { get; set; }
    public int?        TrChalanVNumber    { get; set; }
    public short?       TrReturnVdDataperiod { get; set; }
    public string?      TrReturnVdType    { get; set; }
    public int?        TrReturnVdNumber   { get; set; }
    public int?        TrReturnVdSrNo     { get; set; }
    public string?      TrAccount         { get; set; }
    public string?      TrDebitCcDetail   { get; set; }
    public short?       TrDebitCcCode     { get; set; }
    public DateTime?   TrPaymentDate      { get; set; }
    public string?      TrQuarter         { get; set; }
    public string?      TrAckno           { get; set; }
    public int?        TrCertificateNo    { get; set; }
}
#endregion

#region TdsRegisterExportRow
public class TdsRegisterExportRow
{
    [Display(Name = "Date")]
    [ExportColumn(1)]
    public DateTime TrDate { get; set; }

    [Display(Name = "Sr. No.")]
    [ExportColumn(2)]
    public int TrSrNo { get; set; }

    [Display(Name = "Party")]
    [ExportColumn(3)]
    public int TrParty { get; set; }

    [Display(Name = "TDS A/c")]
    [ExportColumn(4)]
    public string TrTdsCode { get; set; } = string.Empty;

    [Display(Name = "Bill Amt.")]
    [ExportColumn(5)]
    public decimal? TrBillAmount { get; set; }

    [Display(Name = "TDS Amt.")]
    [ExportColumn(6)]
    public decimal? TrTdsAmount { get; set; }

    [Display(Name = "Quarter")]
    [ExportColumn(7)]
    public string? TrQuarter { get; set; }
}
#endregion
