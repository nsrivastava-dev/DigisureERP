using DigisureERP.Application.DTOs.Finance.Activities;

//==============================Application@Services===========================
//== AUTHOR NAME : Raja
//== CREATE DATE : 28 Sep 2026
//== Voucher Entry Validation Logic (static, no DI needed)
//============================================================================
namespace DigisureERP.Application.Services.Finance.Activities;

public static class VoucherEntryValidator
{
    public static VoucherEntryValidationResultDto Validate(VoucherEntrySubmissionDto voucher, VoucherEntryControlSettingsDto settings)
    {
        var result = new VoucherEntryValidationResultDto { IsValid = true };

        if (voucher.LineItems == null || voucher.LineItems.Count == 0)
        {
            AddError(result, "LineItems", "At least one detail line item is required.", "NO_LINES");
            return result;
        }

        switch (voucher.Nature)
        {
            case VoucherNature.Cash:
                ValidateCash(voucher, settings, result);
                break;
            case VoucherNature.Bank:
                ValidateBank(voucher, settings, result);
                break;
            case VoucherNature.Journal:
                ValidateJournal(voucher, settings, result);
                break;
        }

        ValidateLineItems(voucher, result);

        return result;
    }

    private static void ValidateCash(VoucherEntrySubmissionDto v, VoucherEntryControlSettingsDto s, VoucherEntryValidationResultDto r)
    {
        if (string.IsNullOrWhiteSpace(v.CashBankCode))
            AddError(r, "CashBankCode", "Cash GL account must be selected.", "CASH_ACCOUNT_REQUIRED");

        decimal total = v.LineItems.Sum(x => x.Amount);

        if (total > s.MaxCashPayment && (v.TransactionType == 10))
            AddError(r, "Amount", $"Cash payment of {total:N2} exceeds the maximum allowed limit of {s.MaxCashPayment:N2}.", "MAX_CASH_EXCEEDED");
    }

    private static void ValidateBank(VoucherEntrySubmissionDto v, VoucherEntryControlSettingsDto s, VoucherEntryValidationResultDto r)
    {
        if (string.IsNullOrWhiteSpace(v.CashBankCode))
            AddError(r, "CashBankCode", "Bank GL account must be selected.", "BANK_ACCOUNT_REQUIRED");

        if (v.TransactionType == 20 && string.IsNullOrWhiteSpace(v.ChequeNo))
            AddWarning(r, "ChequeNo", "Cheque number is empty for a Bank Payment. Please verify.", "CHEQUE_NO_EMPTY");
    }

    private static void ValidateJournal(VoucherEntrySubmissionDto v, VoucherEntryControlSettingsDto s, VoucherEntryValidationResultDto r)
    {
        if (v.LineItems.Count < 2)
            AddError(r, "LineItems", "Journal voucher requires at least 2 line items.", "JV_MIN_LINES");

        decimal totalDr = v.LineItems.Where(x => IsDebit(x.DebitCredit)).Sum(x => x.Amount);
        decimal totalCr = v.LineItems.Where(x => !IsDebit(x.DebitCredit)).Sum(x => x.Amount);

        if (totalDr != totalCr)
            AddError(r, "Balance", $"Journal voucher is unbalanced. Debit: {totalDr:N2}, Credit: {totalCr:N2}. Difference: {Math.Abs(totalDr - totalCr):N2}.", "JV_UNBALANCED");

        if (s.RestrictCashBankInJV)
        {
            foreach (var item in v.LineItems)
            {
                if (IsCashOrBankAccount(item.AccountCode))
                    AddError(r, "LineItems", $"Account {item.AccountCode} is a cash/bank account. Direct JV entries to cash/bank are restricted.", "JV_CASH_BANK_RESTRICTED");
            }
        }
    }

    private static void ValidateLineItems(VoucherEntrySubmissionDto v, VoucherEntryValidationResultDto r)
    {
        foreach (var item in v.LineItems.Where(x => !x.IsCounterpart))
        {
            if (string.IsNullOrWhiteSpace(item.AccountCode))
                AddError(r, "AccountCode", "Account code is required for all line items.", "ACCOUNT_REQUIRED");

            if (item.Amount <= 0)
                AddError(r, "Amount", $"Amount must be greater than zero for account {item.AccountCode}.", "AMOUNT_ZERO");
        }
    }

    private static bool IsDebit(string? dbCr)
        => dbCr?.ToUpper() is "D" or "DR" || dbCr == "0";

    private static bool IsCashOrBankAccount(string? code)
        => code != null && (code.StartsWith("ZA0", StringComparison.OrdinalIgnoreCase) || code.StartsWith("ZB0", StringComparison.OrdinalIgnoreCase));

    private static void AddError(VoucherEntryValidationResultDto r, string field, string message, string code)
    {
        r.IsValid = false;
        r.Errors.Add(new VoucherEntryValidationErrorDto { Field = field, Message = message, ErrorCode = code });
    }

    private static void AddWarning(VoucherEntryValidationResultDto r, string field, string message, string code)
        => r.Warnings.Add(new VoucherEntryValidationWarningDto { Field = field, Message = message });
}
