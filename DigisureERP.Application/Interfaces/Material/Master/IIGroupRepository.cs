using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Material.Master;
public interface IIGroupRepository
{
    Task<IEnumerable<IGroup>> GetAllAsync();
    Task<IGroup?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(IGroup entity);
    Task<CommonResponse> UpdateAsync(IGroup entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}