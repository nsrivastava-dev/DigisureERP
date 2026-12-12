using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Finance.Master;
public interface INarrationsRepository
{
    Task<IEnumerable<Narrations>> GetAllAsync();
    Task<Narrations?> GetByIdAsync(int id);
    Task<CommonResponse> AddAsync(Narrations entity);
    Task<CommonResponse> UpdateAsync(Narrations entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);

}