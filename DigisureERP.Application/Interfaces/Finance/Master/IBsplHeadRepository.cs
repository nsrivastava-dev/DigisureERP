using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;

namespace DigisureERP.Application.Interfaces.Finance.Master;

// == Added By Jaya on 08.07.2026 BSPL Heads
public interface IBsplHeadRepository
{
    Task<IEnumerable<BsplHead>> GetAllAsync();
    Task<BsplHead?> GetByCodeAsync(decimal code);
    Task<CommonResponse> AddAsync(BsplHead entity);
    Task<CommonResponse> UpdateAsync(BsplHead entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(decimal code);
}
