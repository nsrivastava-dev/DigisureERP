using System.Data;
using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
using DigisureERP.Infrastructure.Persistence;        
//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Material.Master;
public class Material_CategoryRepository : IMaterialCategoryRepository
{
    private readonly DapperContext _ctx;
    public Material_CategoryRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<Material_Category>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<Material_Category>
        (
            "[Material].[Category_GetAll]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region GetByIdAsync
    public async Task<Material_Category?> GetByIdAsync(string cgCode)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<Material_Category>
        (
            "[Material].[Category_Get]"
            , new { cgCode = cgCode }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region AddAsync

    public async Task<CommonResponse> AddAsync(Material_Category entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
        "[Material].[Category_Insert]",
           entity,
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

    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(Material_Category entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
           "[Material].[Category_Update]",
           entity,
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

    #endregion

    #region DeleteAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string cgCode)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Material.Category",
                        PrimaryKeyValue = cgCode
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
                "[Material].[Category_Delete]",
                new
                {
                    cgCode = cgCode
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
                ParentTable = "Material.Category",
                PrimaryKeyColumn = "cgCode",
                PrimaryKeyValue = cgCode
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