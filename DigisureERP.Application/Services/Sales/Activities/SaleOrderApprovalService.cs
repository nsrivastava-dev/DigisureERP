using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Sales.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Services.Sales.Activities;

public class SaleOrderApprovalService
{
    private readonly ISaleOrderApprovalRepository _repo;
    public SaleOrderApprovalService(ISaleOrderApprovalRepository repo) => _repo = repo;

    public async Task<IEnumerable<SaleOrderApprovalListDto>> GetAllAsync(int? DataPeriod, int UserID)
        => await _repo.GetAllAsync(DataPeriod, UserID);

    public async Task<CommonResponse> ApproveAsync(SaleOrderApproveDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _repo.ApproveAsync(dto);
            if (resData != null) response = resData;
        }
        catch (Exception ex)
        {
            response.Code = "999";
            response.Success = false;
            response.Message = ex.Message;
        }
        return response;
    }
}
