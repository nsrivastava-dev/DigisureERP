using DigisureERP.Application.DTOs.MATERIAL.Activity;

namespace DigisureERP.Application.Interfaces.MATERIAL.Activity;

public interface IQuotationRepository
{
    Task<IEnumerable<QuotationListDto>> GetListAsync(QuotationFilterDto filter);
    Task<QuotationDto?> GetAsync(short dataPeriod, string suppCode, string quotNo);
    Task<int> SaveAsync(QuotationSaveDto dto);
    Task<int> DeleteAsync(short dataPeriod, string suppCode, string quotNo);
}
