using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;        
//==============================Application@Interfaces========================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Finance.Master;
public interface IVoucherTypeRepository
{
    Task<IEnumerable<VoucherType>> GetAllAsync();
    Task<VoucherType?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(VoucherType entity);
    Task<CommonResponse> UpdateAsync(VoucherType entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

}