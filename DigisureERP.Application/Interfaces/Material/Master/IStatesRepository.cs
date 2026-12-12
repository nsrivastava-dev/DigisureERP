using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Material.Master;
public interface IStatesRepository
{
    Task<IEnumerable<States>> GetAllAsync();
    Task<States?> GetByIdAsync(short id);
    Task<CommonResponse> AddAsync(States entity); 
    Task<CommonResponse> UpdateAsync(States entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(short id);

}