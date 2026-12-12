using System.ComponentModel.DataAnnotations;
using DigisureERP.Application.Common.Export;

namespace DigisureERP.Application.DTOs.Finance.Activities;

#region BankStatementDto
public class BankStatementDto
{
    public int        BsBank            { get; set; }
    public DateTime    BsDate           { get; set; }
    public int         BsSrNo           { get; set; }
    public decimal      BsAmount        { get; set; }
    public bool        BsDbCr           { get; set; }
    public string?      BsChqNo         { get; set; }
    public int?        BsTag            { get; set; }
    public bool?       BsIntEntry       { get; set; }
    public string?      BsDescription   { get; set; }
    public string?      BsContra        { get; set; }
    public DateTime?   BsValueDt        { get; set; }
    public int?        BsContraBank     { get; set; }
    public DateTime?   BsContraDate     { get; set; }
    public byte?       BsContraSrNoTiny { get; set; }
    public int?        BsContraSrNo     { get; set; }
    public bool?       BsIntrest        { get; set; }
}
#endregion

#region CreateBankStatementDto
public class CreateBankStatementDto
{
    public int        BsBank            { get; set; }
    public DateTime    BsDate           { get; set; }
    public int         BsSrNo           { get; set; }
    public decimal      BsAmount        { get; set; }
    public bool        BsDbCr           { get; set; }
    public string?      BsChqNo         { get; set; }
    public int?        BsTag            { get; set; }
    public bool?       BsIntEntry       { get; set; }
    public string?      BsDescription   { get; set; }
    public string?      BsContra        { get; set; }
    public DateTime?   BsValueDt        { get; set; }
    public int?        BsContraBank     { get; set; }
    public DateTime?   BsContraDate     { get; set; }
    public byte?       BsContraSrNoTiny { get; set; }
    public int?        BsContraSrNo     { get; set; }
    public bool?       BsIntrest        { get; set; }
}
#endregion

#region UpdateBankStatementDto
public class UpdateBankStatementDto
{
    public decimal      BsAmount        { get; set; }
    public bool        BsDbCr           { get; set; }
    public string?      BsChqNo         { get; set; }
    public int?        BsTag            { get; set; }
    public bool?       BsIntEntry       { get; set; }
    public string?      BsDescription   { get; set; }
    public string?      BsContra        { get; set; }
    public DateTime?   BsValueDt        { get; set; }
    public bool?       BsIntrest        { get; set; }
}
#endregion

#region BankStatementImportRowDto
public class BankStatementImportRowDto
{
    public DateTime  BsDate        { get; set; }
    public decimal   BsAmount      { get; set; }
    public bool      BsDbCr        { get; set; }
    public string?   BsChqNo       { get; set; }
    public string?   BsDescription { get; set; }
    public DateTime? BsValueDt     { get; set; }
}
#endregion

#region BankStatementBulkImportDto
public class BankStatementBulkImportDto
{
    public int      BsBank    { get; set; }
    public DateTime FromDate  { get; set; }
    public DateTime ToDate    { get; set; }
    public List<BankStatementImportRowDto> Rows { get; set; } = new();
}
#endregion

#region BankStatementExportRow
public class BankStatementExportRow
{
    [Display(Name = "Bank")]
    [ExportColumn(1)]
    public int BsBank { get; set; }

    [Display(Name = "Date")]
    [ExportColumn(2)]
    public DateTime BsDate { get; set; }

    [Display(Name = "Sr. No.")]
    [ExportColumn(3)]
    public int BsSrNo { get; set; }

    [Display(Name = "Amount")]
    [ExportColumn(4)]
    public decimal BsAmount { get; set; }

    [Display(Name = "Dr/Cr")]
    [ExportColumn(5)]
    public bool BsDbCr { get; set; }

    [Display(Name = "Cheque No.")]
    [ExportColumn(6)]
    public string? BsChqNo { get; set; }

    [Display(Name = "Description")]
    [ExportColumn(7)]
    public string? BsDescription { get; set; }
}
#endregion
