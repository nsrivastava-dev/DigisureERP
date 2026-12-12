using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Interfaces.Sales.Activities;

public interface ISaleOrderApprovalRepository
{
    Task<IEnumerable<SaleOrderApprovalListDto>> GetAllAsync(int? DataPeriod,int UserID);
    Task<CommonResponse> ApproveAsync(SaleOrderApproveDto dto);
}
