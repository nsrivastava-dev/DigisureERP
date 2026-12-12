using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.MATERIAL.Activity;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 27 Aug 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.MATERIAL.Activity;
public interface IBudgetRepository
{
    Task<IEnumerable<Budget>> GetAllAsync();
    Task<Budget?> GetByIdAsync(short bDataperiod, string bCcentre, int bHead, byte bSeason);
    Task<CommonResponse> AddAsync(Budget entity);
    Task<CommonResponse> UpdateAsync(Budget entity);
    Task<CommonResponse> DeleteAsync(short bDataperiod, string bCcentre, int bHead, byte bSeason);

}