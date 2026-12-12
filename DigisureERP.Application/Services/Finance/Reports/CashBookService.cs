using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Interfaces.Finance.Reports;

namespace DigisureERP.Application.Services.Finance.Reports;

public class CashBookService
{
    private readonly ICashBookRepository _repo;
    public CashBookService(ICashBookRepository repo) => _repo = repo;

    public async Task<CashBookResultDto> GetCashBookAsync(CashBookRequestDto dto) =>
        await _repo.GetCashBookAsync(dto);

    public async Task<CashBankBookResultDto> GetCashBankBookAsync(CashBankBookRequestDto dto) =>
        await _repo.GetCashBankBookAsync(dto);
}
