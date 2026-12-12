using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Material.Master;
public interface IMaterialCategoryRepository
{
    Task<IEnumerable<Material_Category>> GetAllAsync();
    Task<Material_Category?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(Material_Category entity); 
    Task<CommonResponse> UpdateAsync(Material_Category entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string cgCode);

}