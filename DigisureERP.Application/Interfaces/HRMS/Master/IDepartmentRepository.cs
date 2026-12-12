using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface IDepartmentRepository
{
    Task<IEnumerable<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(Department_Update entity);
    Task<CommonResponse> UpdateAsync(Department_Update entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);
}