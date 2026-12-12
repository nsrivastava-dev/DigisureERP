using DigisureERP.Application.DTOs.Finance.Activities;

namespace DigisureERP.Application.Interfaces.Finance.Activities;

public interface ICaneSocietyCommissionRepository
{
    Task<short> GetDataPeriodAsync();

    Task<CanePurchasePostResultDto> PostVoucherAsync(
        short dataPeriod, DateTime voucherDate, string userCode, string narration, string linesJson);
}