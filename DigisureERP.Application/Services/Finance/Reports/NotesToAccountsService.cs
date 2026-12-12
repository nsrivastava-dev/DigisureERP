using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Interfaces.Finance.Reports;

namespace DigisureERP.Application.Services.Finance.Reports;

public class NotesToAccountsService(INotesToAccountsRepository repo)
{
    public Task<NotesToAccountsResultDto> GetReportAsync(
        DateTime asOnDate, DateTime? fromDate, DateTime? toDate,
        DateTime? prevAsOnDate, DateTime? prevFromDate, DateTime? prevToDate)
        => repo.GetReportAsync(asOnDate, fromDate, toDate, prevAsOnDate, prevFromDate, prevToDate);
}
