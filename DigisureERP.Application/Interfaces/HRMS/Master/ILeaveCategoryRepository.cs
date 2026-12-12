using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface ILeaveCategoryRepository
{
    Task<IEnumerable<LeaveCategory>> GetAllAsync();
    Task<LeaveCategory?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(LeaveCategory entity); 
    Task<CommonResponse> UpdateAsync(LeaveCategory entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}