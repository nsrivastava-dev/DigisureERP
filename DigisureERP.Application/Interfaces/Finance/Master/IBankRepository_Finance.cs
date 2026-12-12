using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Finance.Master;
public interface IBankRepository_Finance
{
    Task<IEnumerable<BankFinance>> GetAllAsync();
    Task<BankFinance?> GetByIdAsync(int id);
    Task<CommonResponse> AddAsync(BankFinance entity);
    Task<CommonResponse> UpdateAsync(BankFinance entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);

}