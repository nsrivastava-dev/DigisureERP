using DigisureERP.Application.DTOs.Finance.Reports;

namespace DigisureERP.Application.Interfaces.Finance.Reports;

public interface IBalanceSheetRepository
{
    Task<BalanceSheetResultDto> GetFaceAsync(DateTime asOnDate, DateTime? prevAsOnDate);
}
