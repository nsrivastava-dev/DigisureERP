using DigisureERP.Application.DTOs.Finance.Reports;

namespace DigisureERP.Application.Interfaces.Finance.Reports;

public interface ICashBookRepository
{
    Task<CashBookResultDto> GetCashBookAsync(CashBookRequestDto dto);
    Task<CashBankBookResultDto> GetCashBankBookAsync(CashBankBookRequestDto dto);
}
