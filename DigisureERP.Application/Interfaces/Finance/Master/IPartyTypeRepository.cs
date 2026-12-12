using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Finance.Master;
public interface IPartyTypeRepository_Finance
{
    Task<IEnumerable<PartyType_Finance>> GetAllAsync();
    Task<PartyType_Finance?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(PartyType_Finance entity);
    Task<CommonResponse> UpdateAsync(PartyType_Finance entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}