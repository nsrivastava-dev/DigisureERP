using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Material.Master;
public interface IMGroupRepository
{
    Task<IEnumerable<MGroup>> GetAllAsync();
    Task<MGroup?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(MGroup entity);
    Task<CommonResponse> UpdateAsync(MGroup entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}