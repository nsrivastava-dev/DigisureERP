using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.HRMS.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Activities;
using DigisureERP.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Infrastructure.Repositories.HRMS.Activities
{
    public class EmployeeLeaveRepository : IEmployeeLeaveRepository
    {
        private readonly DapperContext _ctx;
        public EmployeeLeaveRepository(DapperContext ctx) => _ctx = ctx;


        #region GetAllAsync
        public async Task<IEnumerable<EmployeeLeave>> GetAllAsync()
            => await _ctx.Connection.QueryAsync<EmployeeLeave>
            (
                "[HRMS].[EmpLeave_GetAll]"
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );
        #endregion


        #region GetByIdAsync

        public async Task<EmployeeLeave?> GetByIdAsync(string ElCode, string ElLhHead, short ElDataperiod)
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<EmployeeLeave>(
                "[HRMS].[EmpLeave_GetById]",
                new
                {
                    ElCode = ElCode,
                    ElLhHead = ElLhHead,
                    ElDataperiod = ElDataperiod
                },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        #endregion


        #region AddAsync
        public async Task<CommonResponse> AddAsync(EmployeeLeave entity)
        {
            var response = new CommonResponse();
            try
            {
                var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
                (
                    "[HRMS].[EmpLeave_Insert]"
                    , entity
                    , commandType: CommandType.StoredProcedure
                    , transaction: _ctx.Transaction
                );
                if (resData != null)
                {
                    response.Code = resData.Code;
                    response.Success = resData.Success;
                    response.Message = resData.Message;
                }
            }
            catch (Exception ex)
            {
                response.Code = "999";
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        #endregion


        #region UpdateAsync

        public async Task<CommonResponse> UpdateAsync(EmployeeLeave entity)
        {
            var res = new CommonResponse();
            try
            {
                var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                    "[HRMS].[EmpLeave_Update]",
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
        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string ElCode, string ElLhHead, short ElDataperiod)
        {
            try
            {
                // 1. Check child records first
                var validationResult = (
                    await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                        "dbo.CheckChildRecords",
                        new
                        {
                            ParentTableName = "HRMS.EMP_LEAVES",
                            PrimaryKeyValue = System.Text.Json.JsonSerializer.Serialize(new
                            {
                                ElCode = ElCode,
                                ElLhHead = ElLhHead,
                                ElDataperiod = Convert.ToString(ElDataperiod)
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
                    "[HRMS].[EmpLeave_Delete]",
                    new
                    {
                        ElCode = ElCode,
                        ElLhHead = ElLhHead,
                        ElDataperiod = ElDataperiod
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
                ParentTable = "HRMS.EMP_LEAVES",
                PrimaryKeyColumn = "ElCode, ElLhHead, ElDataperiod",
                PrimaryKeyValue = System.Text.Json.JsonSerializer.Serialize(new
                        {
                            ElCode = ElCode,
                            ElLhHead = ElLhHead,
                            ElDataperiod = Convert.ToString(ElDataperiod)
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

    }
}
