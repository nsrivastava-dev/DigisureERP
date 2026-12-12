using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface IBankRepository_HRMS
{
    Task<IEnumerable<Bank_HRMS>> GetAllAsync();
    Task<Bank_HRMS?> GetByIdAsync(short id);
    Task<CommonResponse> AddAsync(Bank_HRMS entity);
    Task<CommonResponse> UpdateAsync(Bank_HRMS entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(short id);

}