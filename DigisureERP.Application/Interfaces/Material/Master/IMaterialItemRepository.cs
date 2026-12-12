using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Material.Master;
public interface IMaterialItemRepository
{
    Task<IEnumerable<Material_Item>> GetAllAsync();
    Task<Material_Item?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(Material_Item entity); 
    Task<CommonResponse> UpdateAsync(Material_Item entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}