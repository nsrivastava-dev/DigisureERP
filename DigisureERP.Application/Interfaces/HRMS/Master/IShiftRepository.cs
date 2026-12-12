using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface IShiftRepository
{
    Task<IEnumerable<Shift>> GetAllAsync();
    Task<Shift?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(Shift entity); 
    Task<CommonResponse> UpdateAsync(Shift entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}