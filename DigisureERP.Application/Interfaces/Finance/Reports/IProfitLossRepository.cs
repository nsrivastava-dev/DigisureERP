using DigisureERP.Application.DTOs.Finance.Reports;

namespace DigisureERP.Application.Interfaces.Finance.Reports;

public interface IProfitLossRepository
{
    Task<ProfitLossResultDto> GetFaceAsync(DateTime fromDate, DateTime toDate, DateTime? prevFromDate, DateTime? prevToDate);
}
