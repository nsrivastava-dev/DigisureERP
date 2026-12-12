using System.Data;
using System.Text.Json;
using Dapper;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;
using DigisureERP.Infrastructure.Persistence;

//==============================Infrastructure@Repositories===================
namespace DigisureERP.Infrastructure.Repositories.Sales.Activities;

public class SaleOrderRepository : ISaleOrderRepository
{
    private readonly DapperContext _ctx;
    public SaleOrderRepository(DapperContext ctx) => _ctx = ctx;

    #region Helpers

    private static string ToDetailsJson(IEnumerable<SaleOrderDetail>? details)
        => JsonSerializer.Serialize((details ?? Enumerable.Empty<SaleOrderDetail>()).Select(d => new
        {
            d.ProductCode,
            d.ProductGradeCode,
            d.Quantity,
            d.Rate,
            d.Season,
            d.StandardRemark
        }));

    private static CommonResponse ToResponse(CommonResponse? r)
        => r == null
            ? new CommonResponse { Success = false, Message = "Empty response from database.", Code = "505" }
            : new CommonResponse { Success = r.Success, Message = r.Message, Code = r.Code };

    private static CommonResponse Fail(Exception ex)
        => new CommonResponse { Success = false, Message = ex.Message, Code = "999" };

    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<SaleOrderListDto>> GetAllAsync(int FinancialYearID)
        => await _ctx.Connection.QueryAsync<SaleOrderListDto>(
            "[Sales].[Order_GetAll]",
            new { DataPeriod = FinancialYearID },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);
    #endregion

    #region GetPartiesAsync
    public async Task<IEnumerable<AgentLookupDto>> GetPartiesAsync()
        => await _ctx.Connection.QueryAsync<AgentLookupDto>(
            "[Sales].[GetParties]",
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);
    #endregion

    #region GetNextNumberAsync
    public async Task<int> GetNextNumberAsync(int dataPeriod)
        => await _ctx.Connection.QuerySingleAsync<int>(
            "[Sales].[Order_GetNextNumber]",
            new { DataPeriod = dataPeriod },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);
    #endregion

    #region GetByIdAsync
    public async Task<SaleOrder?> GetByIdAsync(int id, int DataPeriod)
    {
        var entity = await _ctx.Connection.QueryFirstOrDefaultAsync<SaleOrder>(
            "[Sales].[Order_Get]",
            new { SaleOrderNumber = id, DataPeriod },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

        if (entity == null) return null;

        entity.Details = (await _ctx.Connection.QueryAsync<SaleOrderDetail>(
            "[Sales].[OrderDetail_Get]",
            new { SaleOrderNumber = id, DataPeriod = entity.DataPeriod },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction)).ToList();

        return entity;
    }
    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(SaleOrder e)
    {
        try
        {
            var r = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Sales].[Order_Insert]",
                new
                {
                    e.SaleOrderNumber,
                    e.DataPeriod,
                    e.PartyCode,
                    e.OrderDate,
                    e.ValidFromDate,
                    e.ValidTillDate,
                    e.PartyOrderNumber,
                    e.Remarks,
                    e.TotalQuantity,
                    e.CreatedBy,
                    DetailsJson = ToDetailsJson(e.Details)
                },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
            return ToResponse(r);
        }
        catch (Exception ex) { return Fail(ex); }
    }
    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(SaleOrder e)
    {
        try
        {
            var r = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Sales].[Order_Update]",
                new
                {
                    e.SaleOrderNumber,
                    e.DataPeriod,
                    e.PartyCode,
                    e.OrderDate,
                    e.ValidFromDate,
                    e.ValidTillDate,
                    e.PartyOrderNumber,
                    e.Remarks,
                    e.TotalQuantity,
                    DetailsJson = ToDetailsJson(e.Details)
                },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
            return ToResponse(r);
        }
        catch (Exception ex) { return Fail(ex); }
    }
    #endregion

    #region DeleteAsync
    public async Task<CommonResponse> DeleteAsync(int id)
    {
        try
        {
            var r = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Sales].[Order_Delete]",
                new { SaleOrderNumber = id },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
            return ToResponse(r);
        }
        catch (Exception ex) { return Fail(ex); }
    }
    #endregion

    #region SendForApproval
    public async Task<CommonResponse> SendForApproval(int id, int DataPeriod)
    {
        try
        {
            var r = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Sales].[Order_SendForApproval]",
                new { SaleOrderNumber = id, DataPeriod },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
            return ToResponse(r);
        }
        catch (Exception ex) { return Fail(ex); }
    }
    #endregion
}
