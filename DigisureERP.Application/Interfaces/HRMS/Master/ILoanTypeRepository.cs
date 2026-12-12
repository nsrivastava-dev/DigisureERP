using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.HRMS.Master;
public interface ILoanTypeRepository
{
    Task<IEnumerable<LoanType>> GetAllAsync();
    Task<LoanType?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(LoanType entity); 
    Task<CommonResponse> UpdateAsync(LoanType entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}