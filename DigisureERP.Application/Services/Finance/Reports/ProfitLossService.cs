using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Interfaces.Finance.Reports;

namespace DigisureERP.Application.Services.Finance.Reports;

public class ProfitLossService(IProfitLossRepository repo)
{
    public Task<ProfitLossResultDto> GetFaceAsync(DateTime fromDate, DateTime toDate, DateTime? prevFromDate, DateTime? prevToDate)
        => repo.GetFaceAsync(fromDate, toDate, prevFromDate, prevToDate);
}
