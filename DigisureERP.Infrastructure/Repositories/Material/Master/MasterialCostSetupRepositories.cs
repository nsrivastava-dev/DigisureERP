using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
using DigisureERP.Infrastructure.Persistence;
using System.Data;
using System.Reflection.Emit;

namespace DigisureERP.Infrastructure.Repositories.Material.Master;

#region Department 
public class DepartmentRepository : IDepartmentRepository
{
    private readonly DapperContext _ctx;
    public DepartmentRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Department>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<Department>(
            "[Material].[Department_GetAll]", commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    public async Task<Department?> GetByIdAsync(string id)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<Department>(
            "[Material].[Department_Get]", new { DepartmentCode = id }, commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    public async Task<CommonResponse> AddAsync(Department entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
            "[Material].[Department_Insert]", entity, commandType: CommandType.StoredProcedure,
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

    public async Task<CommonResponse> UpdateAsync(Department entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
            "[Material].[Department_Update]", entity, commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);
            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch(Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }
        return res;
    }
       

    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Material.Department",
                        PrimaryKeyValue = id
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
                "[Material].[Department_Delete]",
                new
                {
                    DepartmentCode = id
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
                ParentTable = "Material.Department",
                PrimaryKeyColumn = "DepartmentCode",
                PrimaryKeyValue = id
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
       

    //public async Task<IEnumerable<DepartmentLookupDto>> GetLookupAsync()
    //    => await _ctx.Connection.QueryAsync<DepartmentLookupDto>(
    //        "usp_Department_Lookup", commandType: CommandType.StoredProcedure,
    //        transaction: _ctx.Transaction);
}
#endregion


#region Section 
public class SectionRepository : ISectionRepository
{
    private readonly DapperContext _ctx;
    public SectionRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Section>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<Section>(
            "[Material].[Section_GetAll]", commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    public async Task<Section?> GetByIdAsync(string id)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<Section>(
            "[Material].[Section_Get]", new { SectionCode = id }, commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    public async Task<CommonResponse> AddAsync(Section entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
            "[Material].[Section_Insert]", entity, commandType: CommandType.StoredProcedure,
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

    public async Task<CommonResponse> UpdateAsync(Section entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
            "[Material].[Section_Update]", entity, commandType: CommandType.StoredProcedure,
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Material.Sections",
                        PrimaryKeyValue = id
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
            if (validationResult.Any(x => x.CanDelete == false))
            {
                return validationResult;
            }

            // 3. No child records -> perform actual delete
            var deleteResult = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Material].[Section_Delete]",
                new
                {
                    SectionCode = id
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
                ParentTable = "Material.Sections",
                PrimaryKeyColumn = "SectionCode",
                PrimaryKeyValue = id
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
}

#endregion


#region  Station 
public class StationRepository : IStationRepository
{
    private readonly DapperContext _ctx;
    public StationRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Station>> GetAllAsync()
     => await _ctx.Connection.QueryAsync<Station>(
         "[Material].[Station_GetAll]", commandType: CommandType.StoredProcedure,
         transaction: _ctx.Transaction);

    public async Task<Station?> GetByIdAsync(string id)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<Station>(
            "[Material].[Station_Get]", new { StationCode = id }, commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    public async Task<CommonResponse> AddAsync(Station entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
            "[Material].[Station_Insert]", entity, commandType: CommandType.StoredProcedure,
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

    public async Task<CommonResponse> UpdateAsync(Station entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
            "[Material].[Station_Update]", entity, commandType: CommandType.StoredProcedure,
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Material.Station",
                        PrimaryKeyValue = id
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
                "[Material].[Station_Delete]",
                new
                {
                    StationCode = id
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
                ParentTable = "Material.Station",
                PrimaryKeyColumn = "StationCode",
                PrimaryKeyValue = id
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
}
#endregion

#region CostCentre
public class CCentreRepository : ICCentreRepository
{
    private readonly DapperContext _ctx;
    public CCentreRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<CCentre>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<CCentre>(
            "[Material].[CostCentre_GetAll]", commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    public async Task<CCentre?> GetByIdAsync(string id)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<CCentre>(
            "[Material].[CostCentre_Get]", new { CostCentreCode = id }, commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    public async Task<CommonResponse> AddAsync(CCentre entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
            "[Material].[CostCentre_Insert]", entity, commandType: CommandType.StoredProcedure,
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

    public async Task<CommonResponse> UpdateAsync(CCentre entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
            "[Material].[CostCentre_Update]", entity, commandType: CommandType.StoredProcedure,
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Material.C_Centre",
                        PrimaryKeyValue = id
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
                "[Material].[CostCentre_Delete]",
                new
                {
                    CostCentreCode = id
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
                ParentTable = "Material.C_Centre",
                PrimaryKeyColumn = "CostCentreCode",
                PrimaryKeyValue = id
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


}

#endregion
