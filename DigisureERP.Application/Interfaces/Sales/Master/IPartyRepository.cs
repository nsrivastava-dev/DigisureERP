using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Sales.Master;
public interface IPartyRepository
{
    Task<IEnumerable<Party>> GetAllAsync();
    Task<Party?> GetByIdAsync(int id);
    Task<CommonResponse> AddAsync(Party entity); 
    Task<CommonResponse> UpdateAsync(Party entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);

}