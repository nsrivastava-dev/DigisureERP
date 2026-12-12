using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;

//==============================Application@Interfaces========================
//== AUTHOR NAME : GAURAV SHUKLA 
//== CREATE DATE : 06 Oct 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Sales.Activities;

public interface ISaleAdviceRepository
{
    Task<IEnumerable<SaleAdviceListDto>> GetAllAsync(int FinancialYearID);
    Task<SaleAdvice?> GetByIdAsync(int id, int DataPeriod);
    Task<CommonResponse> AddAsync(SaleAdvice entity);
    Task<CommonResponse> UpdateAsync(SaleAdvice entity);
    Task<CommonResponse> DeleteAsync(int id);

    // Sirf Party Type 'A' wali parties
    Task<IEnumerable<AgentLookupDto>> GetAgentsAsync();

    // MAX(SA_NO) + 1 for given data period
    Task<int> GetNextNumberAsync(int dataPeriod);
    Task<CommonResponse> SendAdviceForApproval(int id, int DataPeriod);
}
