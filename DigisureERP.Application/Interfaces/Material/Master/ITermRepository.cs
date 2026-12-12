using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Material.Master;
public interface ITermRepository
{
    Task<IEnumerable<Term>> GetAllAsync();
    Task<Term?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(Term entity); 
    Task<CommonResponse> UpdateAsync(Term entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}