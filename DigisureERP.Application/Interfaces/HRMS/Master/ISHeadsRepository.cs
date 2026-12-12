using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface ISHeadsRepository
{
    Task<IEnumerable<SHeads>> GetAllAsync();
    Task<SHeads?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(SHeads entity); 
    Task<CommonResponse> UpdateAsync(SHeads entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}