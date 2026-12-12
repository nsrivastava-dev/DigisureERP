using Dapper;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;
using System.Text.Json;
using DigisureERP.Infrastructure.Persistence;
using System.Data;

//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Oct 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Sales.Activities;

public class SaleAdviceRepository : ISaleAdviceRepository
{
    private readonly DapperContext _ctx;

    public SaleAdviceRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync

    public async Task<IEnumerable<SaleAdviceListDto>> GetAllAsync(int FinancialYearID)
    {
        var data = await _ctx.Connection.QueryAsync<SaleAdviceListDto>
        (
            "[Sales].[Advice_GetAll]",
            param : new
            {
                DataPeriod = FinancialYearID
            }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );

        return data;
    }

    #endregion


    #region GetAgentsAsync

    // Agent = Party Type 'A' (Sales.PARTY.P_TYPE = 'A')
    public async Task<IEnumerable<AgentLookupDto>> GetAgentsAsync()
    {
        return await _ctx.Connection.QueryAsync<AgentLookupDto>(
            "[Sales].[GetAgents]",
            transaction: _ctx.Transaction,
            commandType: System.Data.CommandType.StoredProcedure
        );
    }

    #endregion


    #region GetNextNumberAsync

    // Last SA_NO + 1 (us data period ke andar)
    public async Task<int> GetNextNumberAsync(int dataPeriod)
    {
        const string sql = @"Sales.Advice_GetNextAdviceNumber";

        return await _ctx.Connection.QuerySingleAsync<int>
        (
            sql
            , new { DataPeriod = dataPeriod }
            , transaction: _ctx.Transaction,
            commandType : CommandType.StoredProcedure
        );
    }

    #endregion

    #region GetByIdAsync

    public async Task<SaleAdvice?> GetByIdAsync(int id, int DataPeriod)
    {
        var entity = await _ctx.Connection.QueryFirstOrDefaultAsync<SaleAdvice>
        (
            "[Sales].[Advice_Get]"
            , new { SaleAdviceNumber = id,DataPeriod = DataPeriod }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );

        if (entity == null)
            return null;

        entity.Details = (await _ctx.Connection.QueryAsync<SaleAdviceDetail>
        (
            "[Sales].[AdviceDetail_Get]"
            , new { SaleAdviceNumber = id, DataPeriod = entity.DataPeriod }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        )).ToList();

        return entity;
    }

    #endregion
    #region Helper

    // SP ke OPENJSON paths (PascalCase) se match karta hai.
    // SerialNumber nahi bhejna: SP array position se SQ_SR_NO banata hai.
    private static string ToDetailsJson(IEnumerable<SaleAdviceDetail>? details)
        => JsonSerializer.Serialize((details ?? Enumerable.Empty<SaleAdviceDetail>()).Select(d => new
        {
            d.ProductCode,
            d.ProductGradeCode,
            d.Quantity,
            d.Rate,
            d.Season
        }));

    #endregion
    #region AddAsync

    public async Task<CommonResponse> AddAsync(SaleAdvice entity)
    {
        var res = new CommonResponse();

        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Sales].[Advice_Insert]"
                , new
                {
                    entity.SaleAdviceNumber,
                    entity.DataPeriod,
                    entity.ValidFromDate,
                    entity.ValidTillDate,
                    entity.AgentCode,
                    entity.ReferenceNumber,
                    entity.CreatedBy,
                    //entity.ApprovedBy,
                    //entity.ApprovedDate,
                    entity.TotalQuantity,
                    DetailsJson = ToDetailsJson(entity.Details)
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

    #region UpdateAsync

    public async Task<CommonResponse> UpdateAsync(SaleAdvice entity)
    {
        var res = new CommonResponse();

        try
        {
            // Sale_Advice_Update details bhi sambhalta hai.
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Sales].[Advice_Update]"
                , new
                {
                    entity.SaleAdviceNumber,
                    entity.DataPeriod,          // GetById se aaya (501), SP ka param hai
                    entity.ValidFromDate,
                    entity.ValidTillDate,
                    entity.AgentCode,
                    entity.ReferenceNumber,
                    //entity.ApprovedBy,
                    //entity.ApprovedDate,
                    entity.TotalQuantity,
                    DetailsJson = ToDetailsJson(entity.Details)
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

    #region DeleteAsync

    public async Task<CommonResponse> DeleteAsync(int id)
    {
        var res = new CommonResponse();

        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Sales].[Advice_Delete]"
                , new { SaleAdviceNumber = id }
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

    #region GetDetailsAsync

    public async Task<IEnumerable<SaleAdviceDetail>> GetDetailsAsync(
        int saleAdviceNumber,
        short dataPeriod)
        => await _ctx.Connection.QueryAsync<SaleAdviceDetail>
        (
            "[Sales].[AdviceDetail_Get]"
            , new
            {
                SaleAdviceNumber = saleAdviceNumber,
                DataPeriod = dataPeriod
            }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );

    #endregion

    #region Send Advice for Approval

    public async Task<CommonResponse> SendAdviceForApproval(int id, int DataPeriod)
    {
        var res = new CommonResponse();

        try
        {
            // Sale_Advice_Update details bhi sambhalta hai.
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Sales].[Advice_SendAdviceForApproval]"
                , new
                {
                    SaleAdviceNumber = id,
                    DataPeriod = DataPeriod,        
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
