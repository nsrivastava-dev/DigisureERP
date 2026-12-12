using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Sales.Master;
public interface IScrapRepository
{
    Task<IEnumerable<Scrap>> GetAllAsync();
    Task<Scrap?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(Scrap entity); 
    Task<CommonResponse> UpdateAsync(Scrap entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}