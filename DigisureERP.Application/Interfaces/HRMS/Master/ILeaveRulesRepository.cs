using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface ILeaveRulesRepository
{
    Task<IEnumerable<LeaveRules>> GetAllAsync();
    Task<LeaveRules?> GetByIdAsync(string lrCategory, string lrLeave);
    Task<CommonResponse> AddAsync(LeaveRules_Update entity);
    Task<CommonResponse> UpdateAsync(LeaveRules_Update entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string lrCategory, string lrLeave);

}