using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 26 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface IGradeRepository
{
    Task<IEnumerable<Grade>> GetAllAsync();
    Task<Grade?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(Grade entity);
    Task<CommonResponse> UpdateAsync(Grade entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);
}