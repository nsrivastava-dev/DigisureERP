using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.DTOs.Finance.Reports;

//==============================Application@Interfaces=========================
//== AUTHOR NAME : Raja
//== CREATE DATE : 30 Sep 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Finance.Activities;

public interface IBillRecoRepository
{
    Task<BillRecoDataResultDto> GetTaggingDataAsync(string accountCode, DateTime fromDate, DateTime toDate, bool onlyBalance, string? refFilter, decimal? amountFilter);
    Task<List<Finance_AccountLookupDto>> SearchAccountsAsync(string? query);
    Task<BillRecoOperationResultDto> TagVouchersAsync(BillRecoTagRequestDto request);
    Task<BillRecoOperationResultDto> TagOpeningAsync(BillRecoTagOpeningRequestDto request);
    Task<BillRecoOperationResultDto> UntagVoucherAsync(BillRecoUntagRequestDto request);
    Task<BillRecoOperationResultDto> UntagAllPartyAsync(string accountCode);
    Task<BillRecoOperationResultDto> AutoTagFifoAsync(string accountCode, DateTime fromDate, DateTime toDate);
}
