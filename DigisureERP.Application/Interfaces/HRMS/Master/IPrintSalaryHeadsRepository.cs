using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface IPrintSalaryHeadsRepository
{
    Task<IEnumerable<PrintSalaryHeads>> GetAllAsync();
    Task<PrintSalaryHeads?> GetByIdAsync(byte id);
    Task<CommonResponse> AddAsync(PrintSalaryHeads entity); 
    Task<CommonResponse> UpdateAsync(PrintSalaryHeads entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(byte id);

}