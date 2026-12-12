//==============================Application@DTOs===============================
//== AUTHOR NAME : Raja
//== CREATE DATE : 30 Sep 2026
//== Finance Bill Reconciliation (Tag Debtors / Creditors) DTOs
//============================================================================
namespace DigisureERP.Application.DTOs.Finance.Activities;

public class BillRecoVoucherKeyDto
{
    public int DataPeriod { get; set; }
    public string Type { get; set; } = string.Empty;
    public int Number { get; set; }
    public int SrNo { get; set; }
}

public class BillRecoVoucherItemDto
{
    public int VdDataPeriod { get; set; }
    public string VdType { get; set; } = string.Empty;
    public int VdNumber { get; set; }
    public int VdSrNo { get; set; }
    public DateTime? VdDate { get; set; }
    public decimal VdAmount { get; set; }
    public decimal TagAmount { get; set; }
    public decimal BalanceAmount { get; set; }
    public string? VdRefNo { get; set; }
    public DateTime? VdRefDate { get; set; }
    public string? VdChqNo { get; set; }
    public DateTime? VdChqDate { get; set; }
    public string? PrNo { get; set; }
    public DateTime? PrDate { get; set; }
    public string? PoNo { get; set; }
    public DateTime? PoDate { get; set; }
    public string? BillVchType { get; set; }
    public int? BillVchNumber { get; set; }
    public int? BillVchSrNo { get; set; }
    public int? BillVchDataPeriod { get; set; }

    public string Status => BalanceAmount <= 0 ? "Closed" : (TagAmount > 0 ? "Partial" : "Open");
}

public class BillRecoAccountInfoDto
{
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public decimal OpeningBalance { get; set; }
    public bool IsCredit { get; set; }
    public decimal TaggedOpening { get; set; }
    public decimal RemainingOpening => Math.Max(0, OpeningBalance - TaggedOpening);
    public string DrCrText => IsCredit ? "Cr" : "Dr";
}

public class BillRecoSummaryDto
{
    public int TotalDebitCount { get; set; }
    public decimal TotalDebitAmount { get; set; }
    public decimal TotalDebitTagged { get; set; }
    public decimal TotalDebitBalance { get; set; }

    public int TotalCreditCount { get; set; }
    public decimal TotalCreditAmount { get; set; }
    public decimal TotalCreditTagged { get; set; }
    public decimal TotalCreditBalance { get; set; }
}

public class BillRecoDataResultDto
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public BillRecoAccountInfoDto? Account { get; set; }
    public BillRecoSummaryDto Summary { get; set; } = new();
    public List<BillRecoVoucherItemDto> DebitEntries { get; set; } = new();
    public List<BillRecoVoucherItemDto> CreditEntries { get; set; } = new();
}

public class BillRecoTagRequestDto
{
    public BillRecoVoucherKeyDto DebitVoucher { get; set; } = new();
    public BillRecoVoucherKeyDto CreditVoucher { get; set; } = new();
    public decimal? TagAmount { get; set; }
}

public class BillRecoTagOpeningRequestDto
{
    public string AccountCode { get; set; } = string.Empty;
    public BillRecoVoucherKeyDto Voucher { get; set; } = new();
    public bool IsDebit { get; set; }
    public decimal? TagAmount { get; set; }
}

public class BillRecoUntagRequestDto
{
    public BillRecoVoucherKeyDto Voucher { get; set; } = new();
}

public class BillRecoUntagAllRequestDto
{
    public string AccountCode { get; set; } = string.Empty;
}

public class BillRecoAutoTagRequestDto
{
    public string AccountCode { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
}

public class BillRecoOperationResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public decimal TaggedAmount { get; set; }
    public int PairsCount { get; set; }
}
