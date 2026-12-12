using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface ILHeadsRepository
{
    Task<IEnumerable<LHeads>> GetAllAsync();
    Task<LHeads?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(LHeads entity); 
    Task<CommonResponse> UpdateAsync(LHeads entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}