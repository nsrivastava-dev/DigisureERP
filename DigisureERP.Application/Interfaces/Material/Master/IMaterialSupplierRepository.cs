using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Material.Master;
public interface IMaterialSupplierRepository
{
    Task<IEnumerable<Material_Supplier>> GetAllAsync();
    Task<Material_Supplier?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(Material_Supplier entity); 
    Task<CommonResponse> UpdateAsync(Material_Supplier entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}