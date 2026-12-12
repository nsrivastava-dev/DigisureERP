using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface ILeavingReasonRepository
{
    Task<IEnumerable<LeavingReason>> GetAllAsync();
    Task<LeavingReason?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(LeavingReason entity); 
    Task<CommonResponse> UpdateAsync(LeavingReason entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);
}