using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.MATERIAL.Activity;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 11 Aug 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.MATERIAL.Activity;
public interface IQualityRepository
{
    Task<IEnumerable<Quality>> GetAllAsync();
    Task<Quality?> GetByIdAsync(string qcItem, int qcParam);
    Task<CommonResponse> AddAsync(Quality entity);
    Task<CommonResponse> UpdateAsync(Quality entity);
    Task<CommonResponse> DeleteAsync(string qcItem, int qcParam);

}