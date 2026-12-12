using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Sales.Master;
public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(byte id);
    Task<CommonResponse> AddAsync(Product entity); 
    Task<CommonResponse> UpdateAsync(Product entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(byte id);

}