using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Finance.Master;
public interface ITransactionTypeRepository_Finance
{
    Task<IEnumerable<TransactionType_Finance>> GetAllAsync();
    Task<TransactionType_Finance?> GetByIdAsync(int id);
    Task<CommonResponse> AddAsync(TransactionType_Finance entity);
    Task<CommonResponse> UpdateAsync(TransactionType_Finance entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id);

}