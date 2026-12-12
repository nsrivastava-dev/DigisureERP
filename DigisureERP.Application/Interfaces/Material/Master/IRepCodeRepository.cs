using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Material.Master;
public interface IRepCodeRepository
{
    Task<IEnumerable<RepCode>> GetAllAsync();
    Task<RepCode?> GetByIdAsync(int id);
    Task<CommonResponse> AddAsync(RepCode entity); 
     Task<CommonResponse> UpdateAsync(RepCode entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);

}