using Dapper;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;
using DigisureERP.Infrastructure.Persistence;
using System.Data;
using System.Text.Json;

//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 12 Nov 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Sales.Activities;

public class SaleAdviceApprovalRepository : ISaleAdviceApprovalRepository
{
    private readonly DapperContext _ctx;

    public SaleAdviceApprovalRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync

    public async Task<IEnumerable<SaleAdviceApprovalListDto>> GetAllAsync(int? DataPeriod,int UserID)
    {
        return await _ctx.Connection.QueryAsync<SaleAdviceApprovalListDto>
        (
            "[Sales].[AdviceApproval_GetAll]",
            param: new
            {
                DataPeriod = DataPeriod,
                UserID=UserID

            }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    }

    #endregion


    #region GetByIdAsync

    public async Task<SaleAdviceApproval?> GetByIdAsync(int id)
    {
        return await _ctx.Connection.QueryFirstOrDefaultAsync<SaleAdviceApproval>
        (
            "[Sales].[Advice_Get]"
            , new { SaleAdviceNumber = id }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    }

    #endregion


    #region ApproveAsync

    public async Task<CommonResponse> ApproveAsync(SaleAdviceApproveDto dto)
    {
        var res = new CommonResponse();

        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Sales].[Advice_Approve]"
                , new
                {
                    dto.ApprovedBy,
                    dto.ApprovedDate,
                    dto.DataPeriod,
                    dto.SaleAdviceNumber


                }
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );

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

    #endregion
}