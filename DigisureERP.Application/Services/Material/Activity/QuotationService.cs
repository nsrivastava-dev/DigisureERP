using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Application.Interfaces.MATERIAL.Activity;

namespace DigisureERP.Application.Services.MATERIAL.Activity;

public class QuotationService
{
    private readonly IQuotationRepository _repo;
    public QuotationService(IQuotationRepository repo) => _repo = repo;

    public Task<IEnumerable<QuotationListDto>> GetListAsync(QuotationFilterDto filter) => _repo.GetListAsync(filter);
    public Task<QuotationDto?> GetAsync(short dataPeriod, string suppCode, string quotNo) => _repo.GetAsync(dataPeriod, suppCode, quotNo);
    public Task<int> SaveAsync(QuotationSaveDto dto) => _repo.SaveAsync(dto);
    public Task<int> DeleteAsync(short dataPeriod, string suppCode, string quotNo) => _repo.DeleteAsync(dataPeriod, suppCode, quotNo);
}
