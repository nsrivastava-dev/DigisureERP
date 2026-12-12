using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Application.Services.Sales.Activities;
using DigisureERP.Domain.Entities;

//==============================Application@Services===========================
//== AUTHOR NAME : Raja
//== CREATE DATE : 28 Sep 2026
//== Finance Voucher Entry Service (Cash, Bank, Journal)
//============================================================================
namespace DigisureERP.Application.Services.Finance.Activities;

public class VoucherEntryService
{
    private readonly IVoucherEntryRepository _repo;
    private readonly SalePaymentReceiptService _salesService;

    public VoucherEntryService(IVoucherEntryRepository repo, SalePaymentReceiptService salesService)
    {
        _repo = repo;
        _salesService = salesService;
    }

    public async Task<IEnumerable<VoucherEntryTypeLookupDto>> GetVoucherTypesAsync(int? nature)
        => await _repo.GetVoucherTypesAsync(nature.HasValue ? (VoucherNature)nature.Value : null);

    public async Task<IEnumerable<VoucherEntryTransactionTypeLookupDto>> GetTransactionTypesAsync(string? voucherType)
        => await _repo.GetTransactionTypesAsync(voucherType);

    public async Task<IEnumerable<VoucherEntryBankAccountLookupDto>> GetBankAccountsAsync()
        => await _repo.GetBankAccountsAsync();

    public async Task<IEnumerable<VoucherEntryCashAccountLookupDto>> GetCashAccountsAsync()
        => await _repo.GetCashAccountsAsync();

    public async Task<IEnumerable<VoucherEntryAccountLookupDto>> SearchAccountsAsync(string query, int maxResults = 30, bool salesPartyOnly = false)
        => await _repo.SearchAccountsAsync(query, maxResults, salesPartyOnly);

    public async Task<IEnumerable<VoucherEntryCostCentreLookupDto>> GetCostCentresAsync()
        => await _repo.GetCostCentresAsync();

    public async Task<string?> GetPartyChequeNameAsync(string accountCode)
        => await _repo.GetPartyChequeNameAsync(accountCode);

    public async Task<VoucherEntryPartyTdsInfoDto?> GetPartyTdsInfoAsync(string accountCode)
        => await _repo.GetPartyTdsInfoAsync(accountCode);

    public async Task<IEnumerable<VoucherEntryOutstandingBillDto>> GetOutstandingBillsAsync(
        string accountCode, string? currentVoucherType, int? currentVoucherNumber)
        => await _repo.GetOutstandingBillsAsync(accountCode, currentVoucherType, currentVoucherNumber);

    public async Task<VoucherEntryBalanceDto> GetAccountBalanceAsync(string accountCode)
        => new VoucherEntryBalanceDto { AccountCode = accountCode, Balance = await _repo.GetAccountBalanceAsync(accountCode) };

    public async Task<VoucherEntryNextNumberDto> GetNextVoucherNumberAsync(string voucherType, DateTime date)
        => new VoucherEntryNextNumberDto { VoucherType = voucherType, NextNumber = await _repo.GetNextVoucherNumberAsync(voucherType, date) };

    public async Task<VoucherEntryControlSettingsDto> GetControlSettingsAsync()
        => await _repo.GetControlSettingsAsync();

    // Bank Receipt vouchers also carry the Sales Payment Receipt generated for them (null = not generated yet)
    public async Task<VoucherEntryDisplayDto?> GetVoucherAsync(string voucherType, int voucherNumber, short? dataPeriod = null)
    {
        var voucher = await _repo.GetVoucherAsync(voucherType, voucherNumber, dataPeriod);

        if (voucher != null && voucher.TransactionType == 21)
        {
            voucher.SalesReceipt = await _repo.GetSalesReceiptByVoucherAsync(
                voucher.DataPeriod, voucher.VoucherType.Trim(), voucher.VoucherNumber);
        }

        return voucher;
    }

    public async Task<VoucherEntryValidationResultDto> ValidateAsync(VoucherEntrySubmissionDto dto)
    {
        var settings = await _repo.GetControlSettingsAsync();
        ApplyCashAccountFromSettings(dto, settings);
        return VoucherEntryValidator.Validate(dto, settings);
    }

    public async Task<VoucherEntrySaveResultDto> SaveAsync(VoucherEntrySubmissionDto dto)
    {
        var settings = await _repo.GetControlSettingsAsync();
        ApplyCashAccountFromSettings(dto, settings);

        // Edit allowed for ANY data period, but the period must be supplied (read-only)
        if (dto.IsEdit && dto.DataPeriod <= 0)
        {
            return new VoucherEntrySaveResultDto
            {
                Success = false,
                Message = "Data period of the voucher is missing. Please reopen the voucher and try again.",
                Errors = new List<VoucherEntryValidationErrorDto>
            {
                new() { Field = "DataPeriod", Message = "Data period is missing for edit.", ErrorCode = "DATAPERIOD_MISSING" }
            }
            };
        }

        var validation = VoucherEntryValidator.Validate(dto, settings);
        if (!validation.IsValid)
        {
            return new VoucherEntrySaveResultDto
            {
                Success = false,
                Message = "Validation failed. Please fix the errors and try again.",
                Errors = validation.Errors
            };
        }

        ApplyAutoEntries(dto, settings);
        return await _repo.SaveVoucherAsync(dto);
    }

    #region GenerateSalesReceiptAsync OLd
    /*
    // Generates the Sales Payment Receipt for a saved Bank Receipt voucher. One time per voucher.
    public async Task<CommonResponse> GenerateSalesReceiptAsync(
        short dataPeriod, string voucherType, int voucherNumber, SalePaymentReceiptCreateDto dto)
    {

        // const short SalesDataPeriod = 501;   // same value the Sales Payment Receipt page uses
        // Financial Year DataPeriod is supplied from UI Session
        if (dto.DataPeriod <= 0)
            return Fail("400", "Sales Data Period is missing.");

        dto.SaleAdviceDataPeriod ??= dto.DataPeriod;

        try
        {
            var voucher = await _repo.GetVoucherAsync(voucherType, voucherNumber, dataPeriod);
            if (voucher == null)
                return Fail("404", "Voucher not found.");

            if (voucher.TransactionType != 21)
                return Fail("400", "Payment Receipt can be generated only for a Bank Receipt voucher.");

            var type = voucher.VoucherType.Trim();

            // One-time rule: a Sales row already linked to this voucher means it is generated
            var existing = await _repo.GetSalesReceiptByVoucherAsync(voucher.DataPeriod, type, voucher.VoucherNumber);
            if (existing != null)
                return Fail("409", $"Payment Receipt {existing.PaymentReceiptNumber} has already been generated for this voucher.");

            if (dto.PartyCode == null)
                return Fail("400", "Party is required.");

            if (dto.ProductCode == null)
                return Fail("400", "Product is required.");

            var total = (dto.CashAmount ?? 0m) + (dto.Details?.Sum(d => d.Amount ?? 0m) ?? 0m);
            if (total <= 0)
                return Fail("400", "Enter Cash Amount or at least one draft detail.");

            // Fields owned by the server (never trusted from the browser)
            dto.DataPeriod = SalesDataPeriod;
            dto.SaleAdviceDataPeriod ??= SalesDataPeriod;
            dto.VoucherDataPeriod = voucher.DataPeriod;
            dto.VoucherType = type;
            dto.VoucherNumber = voucher.VoucherNumber;
            dto.VoucherSerialNumber = 1;

            return await _salesService.CreateAsync(dto);
        }
        catch (Exception ex)
        {
            return Fail("999", ex.Message);
        }
    }

    private static CommonResponse Fail(string code, string message)
        => new CommonResponse { Success = false, Code = code, Message = message };
    */
    #endregion

    #region GenerateSalesReceiptAsync

    // Generates the Sales Payment Receipt for a saved Bank Receipt voucher. One time per voucher.

    public async Task<CommonResponse> GenerateSalesReceiptAsync(
     short dataPeriod,
     string voucherType,
     int voucherNumber,
     SalePaymentReceiptCreateDto dto)
    {
        try
        {
            // UI se FinancialYearID aayega
            if (dto.DataPeriod <= 0)
                return Fail("400", "Financial Year is missing.");

 
            var voucher = await _repo.GetVoucherAsync(
                voucherType, voucherNumber, dataPeriod);

            if (voucher == null)
                return Fail("404", "Voucher not found.");

            if (voucher.TransactionType != 21)
                return Fail("400",
                    "Payment Receipt can be generated only for a Bank Receipt voucher.");

            var type = voucher.VoucherType.Trim();

            var existing = await _repo.GetSalesReceiptByVoucherAsync(
                voucher.DataPeriod, type, voucher.VoucherNumber);

            if (existing != null)
                return Fail("409",
                    $"Payment Receipt {existing.PaymentReceiptNumber} has already been generated for this voucher.");

            if (dto.PartyCode == null)
                return Fail("400", "Party is required.");

            if (dto.ProductCode == null)
                return Fail("400", "Product is required.");

            var total = (dto.CashAmount ?? 0m) +
                        (dto.Details?.Sum(d => d.Amount ?? 0m) ?? 0m);

            if (total <= 0)
                return Fail("400",
                    "Enter Cash Amount or at least one draft detail.");

            dto.VoucherDataPeriod = voucher.DataPeriod;
            dto.VoucherType = type;
            dto.VoucherNumber = voucher.VoucherNumber;
            dto.VoucherSerialNumber = 1;

            return await _salesService.CreateAsync(dto);
        }
        catch (Exception ex)
        {
            return Fail("999", ex.Message);
        }
    }


    private static CommonResponse Fail(string code, string message)
        => new CommonResponse { Success = false, Code = code, Message = message };

    #endregion

    // Cash voucher: cash account always comes from system parameter, not from the screen
    private static void ApplyCashAccountFromSettings(VoucherEntrySubmissionDto voucher, VoucherEntryControlSettingsDto settings)
    {
        // on edit the voucher keeps its own cash account
        if (voucher.Nature == VoucherNature.Cash && !voucher.IsEdit)
            voucher.CashBankCode = settings.CashAccountCode;
    }

    private static void ApplyAutoEntries(VoucherEntrySubmissionDto voucher, VoucherEntryControlSettingsDto settings)
    {
        // 1. Counterpart cash/bank entry
        if (voucher.Nature == VoucherNature.Cash || voucher.Nature == VoucherNature.Bank)
        {
            ApplyCounterpartEntry(voucher);
        }

        // 2. Journal rounding
        if (voucher.Nature == VoucherNature.Journal && !string.IsNullOrWhiteSpace(settings.RoundingOffAccountCode))
        {
            ApplyJournalRounding(voucher, settings.RoundingOffAccountCode!);
        }

        // 3. Auto receipt numbers
        bool isReceipt = voucher.TransactionType == 11 || voucher.TransactionType == 21;
        if (isReceipt)
        {
            // On edit, keep the receipt number the voucher already has
            var existing = voucher.LineItems.FirstOrDefault(l => l.ReceiptNo.HasValue && l.ReceiptNo > 0);
            int rcptNo = existing?.ReceiptNo ?? (settings.LastReceiptNo + 1);
            DateTime rcptDate = existing?.ReceiptDate ?? voucher.VoucherDate.Date;

            foreach (var line in voucher.LineItems)
            {
                if (!line.ReceiptNo.HasValue || line.ReceiptNo <= 0)
                {
                    line.ReceiptNo = rcptNo;
                    line.ReceiptDate = rcptDate;
                }
            }
        }

        // 4. Normalize serial numbers
        int srNo = 1;
        foreach (var line in voucher.LineItems)
            line.SerialNo = srNo++;
    }

    private static void ApplyCounterpartEntry(VoucherEntrySubmissionDto voucher)
    {
        voucher.LineItems.RemoveAll(x => x.IsCounterpart);
        if (string.IsNullOrWhiteSpace(voucher.CashBankCode)) return;

        bool isPayment = voucher.TransactionType == 10 || voucher.TransactionType == 20;
        string counterpartDbCr = isPayment ? "C" : "D";
        string detailDbCr = isPayment ? "D" : "C";

        foreach (var item in voucher.LineItems)
            if (string.IsNullOrWhiteSpace(item.DebitCredit))
                item.DebitCredit = detailDbCr;

        decimal dr = voucher.LineItems.Where(x => IsDebit(x.DebitCredit)).Sum(x => x.Amount);
        decimal cr = voucher.LineItems.Where(x => !IsDebit(x.DebitCredit)).Sum(x => x.Amount);
        decimal total = isPayment ? dr - cr : cr - dr;   // net amount
        if (total <= 0) return;

        voucher.LineItems.Insert(0, new VoucherEntryLineItemDto
        {
            SerialNo = 1,
            AccountCode = voucher.CashBankCode,
            AccountName = voucher.Nature == VoucherNature.Cash ? "CASH IN HAND" : "BANK ACCOUNT",
            DebitCredit = counterpartDbCr,
            Amount = total,
            Narration1 = !string.IsNullOrWhiteSpace(voucher.MasterNarration)
                ? (voucher.MasterNarration.Length > 50 ? voucher.MasterNarration.Substring(0, 50) : voucher.MasterNarration)
                : (isPayment ? "Payment" : "Receipt"),
            ChequeNo = voucher.Nature == VoucherNature.Bank ? voucher.ChequeNo : null,
            ChequeDate = voucher.Nature == VoucherNature.Bank ? voucher.ChequeDate : null,
            ChequeName = voucher.Nature == VoucherNature.Bank ? voucher.ChequeName : null,
            IsCounterpart = true
        });
    }

    private static void ApplyJournalRounding(VoucherEntrySubmissionDto voucher, string roundingAccCode)
    {
        decimal totalDr = voucher.LineItems.Where(x => IsDebit(x.DebitCredit)).Sum(x => x.Amount);
        decimal totalCr = voucher.LineItems.Where(x => !IsDebit(x.DebitCredit)).Sum(x => x.Amount);
        decimal diff = totalDr - totalCr;

        if (Math.Abs(diff) > 0 && Math.Abs(diff) <= 2.00m)
        {
            voucher.LineItems.Add(new VoucherEntryLineItemDto
            {
                AccountCode = roundingAccCode,
                AccountName = "ROUNDING OFF",
                Amount = Math.Abs(diff),
                DebitCredit = diff > 0 ? "C" : "D",
                Narration1 = "Auto rounding off adjustment"
            });
        }
    }

    private static bool IsDebit(string? dbCr)
        => dbCr?.ToUpper() is "D" or "DR" || dbCr == "0";
}