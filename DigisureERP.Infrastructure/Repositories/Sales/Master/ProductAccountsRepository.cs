using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Sales.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;
using DigisureERP.Infrastructure.Persistence;
using System.Data;
//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Sales.Master;
public class ProductAccountsRepository : IProductAccountsRepository
{
    private readonly DapperContext _ctx;
    public ProductAccountsRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<ProductAccounts>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<ProductAccounts>
        (
            "[Sales].[ProductAccounts_GetAll]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region GetByIdAsync
    public async Task<ProductAccounts?> GetByIdAsync(byte paType, byte paSaleType, bool paFree, string paSeason)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<ProductAccounts>
        (
            "[Sales].[ProductAccounts_Get]"
            , new { PaType = paType, PaSaleType = paSaleType, PaFree = paFree, PaSeason = paSeason }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region AddAsync

    public async Task<CommonResponse> AddAsync(ProductAccounts entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
            "[Sales].[ProductAccounts_Insert]"
            , entity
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
    public async Task<CommonResponse> UpdateAsync(ProductAccounts entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
            "[Sales].[ProductAccounts_Update]"
            , entity, commandType: CommandType.StoredProcedure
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(byte paType, byte paSaleType, bool paFree, string paSeason)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Sales.PRODUCT_ACCOUNTS",
                        PrimaryKeyValue = System.Text.Json.JsonSerializer.Serialize(new
                        {
                            paType = Convert.ToString(paType),
                            paSaleType = Convert.ToString(paSaleType),
                            paFree = Convert.ToString(paFree),
                            paSeason = paSeason
                        })
                    },
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction
                )
            ).ToList();

            if (!validationResult.Any())
            {
                return new List<CheckChildRecordsResultDto>
            {
                new CheckChildRecordsResultDto
                {
                    Success = false,
                    Code = "999",
                    Message = "Unable to validate child records.",
                    CanDelete = false
                }
            };
            }

            // 2. If child records exist, return the WHOLE result set
            var validation = validationResult.First();

            if (validation.CanDelete == false)
            {
                return validationResult;
            }

            // 3. No child records -> perform actual delete
            var deleteResult = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Sales].[ProductAccounts_Delete]",
                new
                {
                    PaType = paType,
                    PaSaleType = paSaleType,
                    PaFree = paFree,
                    PaSeason = paSeason
                },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction
            );

            return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Success = deleteResult?.Success,
                Message = deleteResult?.Message,
                Code = deleteResult?.Code,
                CanDelete = true,
                ParentTable = "Sales.PRODUCT_ACCOUNTS",
                PrimaryKeyColumn = "paType, paSaleType, paFree, paSeason",
                PrimaryKeyValue = System.Text.Json.JsonSerializer.Serialize(new
                        {
                            paType = Convert.ToString(paType),
                            paSaleType = Convert.ToString(paSaleType),
                            paFree = Convert.ToString(paFree),
                            paSeason = paSeason
                        })
            }
        };
        }
        catch (Exception ex)
        {
            return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Success = false,
                Message = ex.Message,
                Code = "999",
                CanDelete = false
            }
        };
        }

    }
    #endregion

    #region GetDetailsAsync

    #endregion
}