using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Interfaces.Finance.Reports;

namespace DigisureERP.Application.Services.Finance.Reports;

public class BalanceSheetService(IBalanceSheetRepository repo)
{
    public Task<BalanceSheetResultDto> GetFaceAsync(DateTime asOnDate, DateTime? prevAsOnDate)
        => repo.GetFaceAsync(asOnDate, prevAsOnDate);
}
