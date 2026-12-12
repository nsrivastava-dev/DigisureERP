using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;

//==============================Application@Interfaces========================
namespace DigisureERP.Application.Interfaces.Sales.Activities;

public interface ISaleOrderRepository
{
    Task<IEnumerable<SaleOrderListDto>> GetAllAsync(int FinancialYearID);
    Task<SaleOrder?> GetByIdAsync(int id, int DataPeriod);
    Task<CommonResponse> AddAsync(SaleOrder entity);
    Task<CommonResponse> UpdateAsync(SaleOrder entity);
    Task<CommonResponse> DeleteAsync(int id);
    Task<IEnumerable<AgentLookupDto>> GetPartiesAsync();               
    Task<int> GetNextNumberAsync(int dataPeriod);
    Task<CommonResponse> SendForApproval(int id, int DataPeriod);
}
