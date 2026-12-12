using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface ISectionRepository
{
    Task<IEnumerable<Section>> GetAllAsync();
    Task<Section?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(Section_Update entity); 
    Task<CommonResponse> UpdateAsync(Section_Update entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}