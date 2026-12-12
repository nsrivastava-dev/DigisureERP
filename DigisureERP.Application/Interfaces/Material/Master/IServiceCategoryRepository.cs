using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Material.Master;
public interface IServiceCategoryRepository
{
    Task<IEnumerable<ServiceCategory>> GetAllAsync();
    Task<ServiceCategory?> GetByIdAsync(short id);
     Task<CommonResponse> AddAsync(ServiceCategory entity); 
     Task<CommonResponse> UpdateAsync(ServiceCategory entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(short id);

}