using DigisureERP.Application.DTOs.Finance.Reports;

namespace DigisureERP.Application.Interfaces.Finance.Reports;

public interface INotesToAccountsRepository
{
    Task<NotesToAccountsResultDto> GetReportAsync(
        DateTime asOnDate, DateTime? fromDate, DateTime? toDate,
        DateTime? prevAsOnDate, DateTime? prevFromDate, DateTime? prevToDate);
}
