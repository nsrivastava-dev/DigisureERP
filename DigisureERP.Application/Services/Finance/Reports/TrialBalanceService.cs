using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Interfaces.Finance.Reports;

//==============================Application@Services==========================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.Application.Services.Finance.Reports;
public class TrialBalanceService
{
    private readonly ITrialBalanceRepository _repo;
    public TrialBalanceService(ITrialBalanceRepository repo) => _repo = repo;

    public Task<Finance_TrialBalanceApiResponse> GetTrialBalanceAsync(DateTime fromDate, DateTime toDate, bool showZeroBalances)
        => _repo.GetTrialBalanceAsync(fromDate, toDate, showZeroBalances);

    public Task<List<Finance_TrialGroupLeafDto>> GetLeafGroupsAsync()
        => _repo.GetLeafGroupsAsync();

    public Task<List<Finance_AccountMappingItemDto>> GetAccountMappingListAsync(DateTime fromDate, DateTime toDate, bool unassignedOnly)
        => _repo.GetAccountMappingListAsync(fromDate, toDate, unassignedOnly);

    public Task<Finance_AssignGroupResponse> AssignGroupAsync(List<string> accountCodes, string? groupCode)
        => _repo.AssignGroupAsync(accountCodes, groupCode);
}
