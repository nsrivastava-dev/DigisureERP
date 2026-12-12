using System.Data;
using Dapper;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories.Sales.Activities;

public class SaleOrderApprovalRepository : ISaleOrderApprovalRepository
{
    private readonly DapperContext _ctx;
    public SaleOrderApprovalRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<SaleOrderApprovalListDto>> GetAllAsync(int? DataPeriod,int UserID)
        => await _ctx.Connection.QueryAsync<SaleOrderApprovalListDto>(
            "[Sales].[OrderApproval_GetAll]",
            new 
            { 
                DataPeriod, 
                UserID
            },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    public async Task<CommonResponse> ApproveAsync(SaleOrderApproveDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Sales].[Order_Approve]",
                new
                {
                    dto.SaleOrderNumber,
                    dto.DataPeriod,
                    dto.ApprovedBy,
                    dto.ApprovedDate
                },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);

            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }
        return res;
    }
}
