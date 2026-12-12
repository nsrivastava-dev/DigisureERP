using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Services.Finance.Activities;

public class BankReconciliationService
{
    private readonly IBankReconciliationRepository _repo;
    public BankReconciliationService(IBankReconciliationRepository repo) => _repo = repo;

    public async Task<CommonResponse> AutoProcessAsync(BankRecoAutoProcessDto dto)
    {
        var res = new CommonResponse();
        try { res = await _repo.AutoProcessAsync(dto); }
        catch (Exception ex) { res.Success = false; res.Message = ex.Message; res.Code = "999"; }
        return res;
    }

    public async Task<IEnumerable<BankRecoVoucherRow>> GetVouchersAsync(BankRecoGetVouchersDto dto)
        => await _repo.GetVouchersAsync(dto);

    public async Task<IEnumerable<BankRecoBsRow>> GetBankStatementsAsync(BankRecoGetBankStatementsDto dto)
        => await _repo.GetBankStatementsAsync(dto);

    public async Task<CommonResponse> ManualTagAsync(BankRecoManualTagDto dto)
    {
        var res = new CommonResponse();
        try { res = await _repo.ManualTagAsync(dto); }
        catch (Exception ex) { res.Success = false; res.Message = ex.Message; res.Code = "999"; }
        return res;
    }

    public async Task<BankRecoStatementResult> GetStatementAsync(BankRecoStatementDto dto)
        => await _repo.GetStatementAsync(dto);
}
