using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Activities;

#region VoucherDto
public class VoucherDto
{
    public short DataPeriod { get; set; }
    public string Type { get; set; } = string.Empty;
    public int Number { get; set; }
    public DateTime Date { get; set; }
    public int Transactions { get; set; }
    public string Entry { get; set; } = string.Empty;
    public string? Pass { get; set; }
    public string? Post { get; set; }
    public string? Sanction { get; set; }
    public string? Narration { get; set; }
    public int? BhCode { get; set; }
    public short? Encls { get; set; }
    public int? RtgsNo { get; set; }
    public int? SalesReceiptNo { get; set; }
    public int? SalesReceiptDataPeriod { get; set; }
}
#endregion

#region CreateVoucherDto
public class CreateVoucherDto
{
    public short DataPeriod { get; set; }
    public string Type { get; set; } = string.Empty;
    public int Number { get; set; }
    public DateTime Date { get; set; }
    public int Transactions { get; set; }
    public string Entry { get; set; } = string.Empty;
    public string? Pass { get; set; }
    public string? Post { get; set; }
    public string? Sanction { get; set; }
    public string? Narration { get; set; }
    public int? BhCode { get; set; }
    public short? Encls { get; set; }
    public int? RtgsNo { get; set; }
}
#endregion

#region UpdateVoucherDto
public class UpdateVoucherDto
{
    public DateTime Date { get; set; }
    public int Transactions { get; set; }
    public string Entry { get; set; } = string.Empty;
    public string? Pass { get; set; }
    public string? Post { get; set; }
    public string? Sanction { get; set; }
    public string? Narration { get; set; }
    public int? BhCode { get; set; }
    public short? Encls { get; set; }
    public int? RtgsNo { get; set; }
}
#endregion

#region VoucherExportRow
public class VoucherExportRow
{
    [Display(Name = "Data Period")][ExportColumn(1)] public short DataPeriod { get; set; }
    [Display(Name = "Type")][ExportColumn(2)] public string Type { get; set; } = string.Empty;
    [Display(Name = "Number")][ExportColumn(3)] public int Number { get; set; }
    [Display(Name = "Date")][ExportColumn(4)] public DateTime Date { get; set; }
    [Display(Name = "Narration")][ExportColumn(5)] public string? Narration { get; set; }
}
#endregion

#region VoucherDetailDto
public class VoucherDetailDto
{
    public short DataPeriod { get; set; }
    public string Type { get; set; } = string.Empty;
    public int Number { get; set; }
    public int SrNo { get; set; }
    public string AcCode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public bool DbCr { get; set; }
    public decimal? Qty { get; set; }
    public string? CcDetail { get; set; }
    public short? CcCode { get; set; }
    public string? Narr1 { get; set; }
    public string? Narr2 { get; set; }
    public string? Narr3 { get; set; }
    public string? ChqName { get; set; }
    public int? RcptNo { get; set; }
    public DateTime? RcptDate { get; set; }
    public byte? Tag { get; set; }
    public int? RefNo { get; set; }
    public DateTime? RefDate { get; set; }
    public string? ChqNo { get; set; }
    public DateTime? ChqDate { get; set; }
    public int? BankCode { get; set; }
    public DateTime? BankDate { get; set; }
    public int? BankSerial { get; set; }
    public string? CtType { get; set; }
    public int? CtNumber { get; set; }
    public int? CtSrNo { get; set; }
    public bool? Contra { get; set; }
    public string? BillVchType { get; set; }
    public int? BillVchNumber { get; set; }
    public short? BillVchSrno { get; set; }
    public string? PoNo { get; set; }
    public DateTime? PoDate { get; set; }
    public string? BillNo { get; set; }
    public DateTime? BillDate { get; set; }
}
#endregion

#region CreateVoucherDetailDto
public class CreateVoucherDetailDto
{
    public short DataPeriod { get; set; }
    public string Type { get; set; } = string.Empty;
    public int Number { get; set; }
    public int SrNo { get; set; }
    public string AcCode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public bool DbCr { get; set; }
    public decimal? Qty { get; set; }
    public string? CcDetail { get; set; }
    public short? CcCode { get; set; }
    public string? Narr1 { get; set; }
    public string? Narr2 { get; set; }
    public string? ChqName { get; set; }
    public int? RcptNo { get; set; }
    public DateTime? RcptDate { get; set; }
    public byte? Tag { get; set; }
    public int? RefNo { get; set; }
    public DateTime? RefDate { get; set; }
    public string? ChqNo { get; set; }
    public DateTime? ChqDate { get; set; }
    public int? BankCode { get; set; }
    public DateTime? BankDate { get; set; }
    public int? BankSerial { get; set; }
    public string? CtType { get; set; }
    public int? CtNumber { get; set; }
    public int? CtSrNo { get; set; }
    public bool? Contra { get; set; }
    public string? BillVchType { get; set; }
    public int? BillVchNumber { get; set; }
    public short? BillVchSrno { get; set; }
    public string? PoNo { get; set; }
    public DateTime? PoDate { get; set; }
    public string? BillNo { get; set; }
    public DateTime? BillDate { get; set; }
}
#endregion

#region UpdateVoucherDetailDto
public class UpdateVoucherDetailDto
{
    public string AcCode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public bool DbCr { get; set; }
    public decimal? Qty { get; set; }
    public string? CcDetail { get; set; }
    public short? CcCode { get; set; }
    public string? Narr1 { get; set; }
    public string? Narr2 { get; set; }
    public string? ChqName { get; set; }
    public int? RcptNo { get; set; }
    public DateTime? RcptDate { get; set; }
    public byte? Tag { get; set; }
    public int? RefNo { get; set; }
    public DateTime? RefDate { get; set; }
    public string? ChqNo { get; set; }
    public DateTime? ChqDate { get; set; }
    public int? BankCode { get; set; }
    public DateTime? BankDate { get; set; }
    public int? BankSerial { get; set; }
    public string? CtType { get; set; }
    public int? CtNumber { get; set; }
    public int? CtSrNo { get; set; }
    public bool? Contra { get; set; }
    public string? BillVchType { get; set; }
    public int? BillVchNumber { get; set; }
    public short? BillVchSrno { get; set; }
    public string? PoNo { get; set; }
    public DateTime? PoDate { get; set; }
    public string? BillNo { get; set; }
    public DateTime? BillDate { get; set; }
}
#endregion

#region VoucherDetailExportRow
public class VoucherDetailExportRow
{
    [Display(Name = "Type")][ExportColumn(1)] public string Type { get; set; } = string.Empty;
    [Display(Name = "Number")][ExportColumn(2)] public int Number { get; set; }
    [Display(Name = "Sr No")][ExportColumn(3)] public int SrNo { get; set; }
    [Display(Name = "A/c Code")][ExportColumn(4)] public string AcCode { get; set; } = string.Empty;
    [Display(Name = "Amount")][ExportColumn(5)] public decimal Amount { get; set; }
    [Display(Name = "Is Debit")][ExportColumn(6)] public bool DbCr { get; set; }
}
#endregion
