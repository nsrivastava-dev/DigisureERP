using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Sales.Master;
public interface IStockRepository
{
    Task<IEnumerable<Stock>> GetAllAsync();
    Task<Stock?> GetByIdAsync(string stType, byte stProduct, byte stGrade);
    Task<CommonResponse> AddAsync(Stock entity);
    Task<CommonResponse> UpdateAsync(Stock entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string stType, byte stProduct, byte stGrade);

}