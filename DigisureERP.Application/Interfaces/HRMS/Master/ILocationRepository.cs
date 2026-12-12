using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 26 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface ILocationRepository
{
    Task<IEnumerable<Location>> GetAllAsync();
    Task<Location?> GetByIdAsync(int id);
    Task<CommonResponse> AddAsync(Location entity);
    Task<CommonResponse> UpdateAsync(Location entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);
}