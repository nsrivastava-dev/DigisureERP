using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Finance.Master;
public interface IFaLocationRepository
{
    Task<IEnumerable<FaLocation>> GetAllAsync();
    Task<FaLocation?> GetByIdAsync(byte id);
    Task<CommonResponse> AddAsync(FaLocation entity);
    Task<CommonResponse> UpdateAsync(FaLocation entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(byte id);

}