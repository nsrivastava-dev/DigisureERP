using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Sales.Master;
public interface IProductAccountsRepository
{
    Task<IEnumerable<ProductAccounts>> GetAllAsync();
    Task<ProductAccounts?> GetByIdAsync(byte paType, byte paSaleType, bool paFree, string paSeason);
    Task<CommonResponse> AddAsync(ProductAccounts entity);

    Task<CommonResponse> UpdateAsync(ProductAccounts entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(byte paType, byte paSaleType, bool paFree, string paSeason);

}