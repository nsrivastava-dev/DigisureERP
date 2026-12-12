using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Interfaces.Finance.Activities;

public interface IBankReconciliationRepository
{
    Task<CommonResponse> AutoProcessAsync(BankRecoAutoProcessDto dto);
    Task<IEnumerable<BankRecoVoucherRow>> GetVouchersAsync(BankRecoGetVouchersDto dto);
    Task<IEnumerable<BankRecoBsRow>> GetBankStatementsAsync(BankRecoGetBankStatementsDto dto);
    Task<CommonResponse> ManualTagAsync(BankRecoManualTagDto dto);
    Task<BankRecoStatementResult> GetStatementAsync(BankRecoStatementDto dto);
}
