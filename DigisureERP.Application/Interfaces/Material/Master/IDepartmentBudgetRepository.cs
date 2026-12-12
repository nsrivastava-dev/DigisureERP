using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Material.Master;
public interface IDepartmentBudgetRepository
{
    Task<IEnumerable<DepartmentBudget>> GetAllAsync();
    Task<DepartmentBudget?> GetByIdAsync(short bDataperiod, string bDepartment, int bBudgetCode);
    Task<CommonResponse> AddAsync(DepartmentBudget entity);
    Task<CommonResponse> UpdateAsync(DepartmentBudget entity);
    Task<CommonResponse> DeleteAsync(short bDataperiod, string bDepartment, int bBudgetCode);

}