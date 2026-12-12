using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Finance.Master;
public interface IFaBlockRepository
{
    Task<IEnumerable<FaBlock>> GetAllAsync();
    Task<FaBlock?> GetByIdAsync(byte id);
    Task<CommonResponse> AddAsync(FaBlock entity);
    Task<CommonResponse> UpdateAsync(FaBlock entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(byte id);

}