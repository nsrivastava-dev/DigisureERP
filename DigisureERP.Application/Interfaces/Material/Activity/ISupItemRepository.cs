using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.MATERIAL.Activity;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 10 Aug 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.MATERIAL.Activity;
public interface ISupItemRepository
{
    Task<IEnumerable<SupItem>> GetAllAsync();
    Task<SupItem?> GetByIdAsync(string siSupp, string siItem);
    Task<CommonResponse> AddAsync(SupItem entity);
    Task<CommonResponse> UpdateAsync(SupItem entity);
    Task<CommonResponse> DeleteAsync(string siSupp, string siItem);

}