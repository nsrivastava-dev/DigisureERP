using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Sales.Master;
public interface IProductGradeRepository
{
    Task<IEnumerable<ProductGrade>> GetAllAsync();
    Task<ProductGrade?> GetByIdAsync(byte pgCode, byte pgGrade);
    Task<CommonResponse> AddAsync(ProductGrade entity);

    Task<CommonResponse> UpdateAsync(ProductGrade entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(byte pgCode, byte pgGrade);

}