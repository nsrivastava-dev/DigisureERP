using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.DTOs.Sales.Activities;

//==============================Application@Interfaces=========================
//== AUTHOR NAME : Raja
//== CREATE DATE : 28 Sep 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Finance.Activities;

public interface IVoucherEntryRepository
{
    Task<IEnumerable<VoucherEntryTypeLookupDto>> GetVoucherTypesAsync(VoucherNature? nature = null);
    Task<IEnumerable<VoucherEntryTransactionTypeLookupDto>> GetTransactionTypesAsync(string? voucherType = null);
    Task<IEnumerable<VoucherEntryBankAccountLookupDto>> GetBankAccountsAsync();
    Task<IEnumerable<VoucherEntryCashAccountLookupDto>> GetCashAccountsAsync();
    Task<IEnumerable<VoucherEntryAccountLookupDto>> SearchAccountsAsync(string query, int maxResults = 30,bool salesPartyOnly = false);
    Task<IEnumerable<VoucherEntryCostCentreLookupDto>> GetCostCentresAsync();
    Task<string?> GetPartyChequeNameAsync(string accountCode);
    Task<VoucherEntryPartyTdsInfoDto?> GetPartyTdsInfoAsync(string accountCode);
    Task<IEnumerable<VoucherEntryOutstandingBillDto>> GetOutstandingBillsAsync(string accountCode, string? currentVoucherType, int? currentVoucherNumber);
    Task<decimal> GetAccountBalanceAsync(string accountCode);
    Task<int> GetNextVoucherNumberAsync(string voucherType, DateTime voucherDate);
    Task<int> GetNextReceiptNumberAsync();
    Task<VoucherEntryControlSettingsDto> GetControlSettingsAsync();
    Task<VoucherEntrySaveResultDto> SaveVoucherAsync(VoucherEntrySubmissionDto voucher);
    Task<VoucherEntryDisplayDto?> GetVoucherAsync(string voucherType, int voucherNumber, short? dataPeriod = null);
    Task<SalePaymentReceiptDto?> GetSalesReceiptByVoucherAsync(short voucherDataPeriod, string voucherType, int voucherNumber);
}
