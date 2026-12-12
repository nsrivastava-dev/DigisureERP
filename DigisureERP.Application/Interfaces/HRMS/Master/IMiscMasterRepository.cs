using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface IMiscMasterRepository
{
    Task<IEnumerable<MiscMaster>> GetAllAsync();
    Task<MiscMaster?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(MiscMaster entity); 
    Task<CommonResponse> UpdateAsync(MiscMaster entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}