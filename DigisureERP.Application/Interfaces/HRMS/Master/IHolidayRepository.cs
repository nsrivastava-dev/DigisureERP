using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface IHolidayRepository
{
    Task<IEnumerable<Holiday>> GetAllAsync();
    Task<Holiday?> GetByIdAsync(DateTime id);
    Task<CommonResponse> AddAsync(Holiday entity); 
    Task<CommonResponse> UpdateAsync(Holiday entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}