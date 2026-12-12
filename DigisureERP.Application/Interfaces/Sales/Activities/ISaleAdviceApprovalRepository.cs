using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;

namespace DigisureERP.Application.Interfaces.Sales.Activities;

public interface ISaleAdviceApprovalRepository
{
    Task<IEnumerable<SaleAdviceApprovalListDto>> GetAllAsync(int? DataPeriod,int UserID);
    Task<SaleAdviceApproval?> GetByIdAsync(int id);
    Task<CommonResponse> ApproveAsync(SaleAdviceApproveDto dto);
}