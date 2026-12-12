using DigisureERP.Application.DTOs.Finance.Reports;

//==============================Application@Interfaces========================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Finance.Reports;
public interface ITrialBalanceRepository
{
    Task<Finance_TrialBalanceApiResponse> GetTrialBalanceAsync(DateTime fromDate, DateTime toDate, bool showZeroBalances);
    Task<List<Finance_TrialGroupLeafDto>> GetLeafGroupsAsync();
    Task<List<Finance_AccountMappingItemDto>> GetAccountMappingListAsync(DateTime fromDate, DateTime toDate, bool unassignedOnly);
    Task<Finance_AssignGroupResponse> AssignGroupAsync(List<string> accountCodes, string? groupCode);
}
