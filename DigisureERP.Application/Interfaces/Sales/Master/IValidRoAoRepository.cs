using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Sales.Master;
public interface IValidRoAoRepository
{
    Task<IEnumerable<ValidRoAo>> GetAllAsync();
    Task<ValidRoAo?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(ValidRoAo entity); 
    Task<CommonResponse> UpdateAsync(ValidRoAo entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}