using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.HRMS.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
using DigisureERP.Domain.Entities.HRMS.Activities;
using DigisureERP.Domain.Entities.HRMS.Master;
using DigisureERP.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Infrastructure.Repositories.HRMS.Activities
{
    public class EmployeeAccountsRepository : IEmployeeAccountsRepository
    {
        private readonly DapperContext _ctx;
        public EmployeeAccountsRepository(DapperContext ctx) => _ctx = ctx;


        #region GetAllAsync
        public async Task<IEnumerable<EmployeeAccounts>> GetAllAsync()
            => await _ctx.Connection.QueryAsync<EmployeeAccounts>
            (
                "[HRMS].[EmpAccounts_GetAll]"
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );
        #endregion


        #region GetByIdAsync

        public async Task<EmployeeAccounts?> GetByIdAsync(string EaCode, byte EaSrNo)
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<EmployeeAccounts>(
                "[HRMS].[EmpAccounts_GetById]",
                new
                {
                    EaCode = EaCode,
                    EaSrNo = EaSrNo
                },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        #endregion

        #region AddAsync
        public async Task<CommonResponse> AddAsync(EmployeeAccounts entity)
        {
            var response = new CommonResponse();
            try
            {
                var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
                (
                    "[HRMS].[EmpAccounts_Insert]"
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

        public async Task<CommonResponse> UpdateAsync(EmployeeAccounts entity)
        {
            var res = new CommonResponse();
            try
            {
                var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                    "[HRMS].[EmpAccounts_Update]",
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
        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string EaCode, byte EaSrNo)
        {
            try
            {
                // 1. Check child records first
                var validationResult = (
                    await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                        "dbo.CheckChildRecords",
                        new
                        {
                            ParentTableName = "HRMS.EMP_ACCOUNTS",
                            PrimaryKeyValue = System.Text.Json.JsonSerializer.Serialize(new
                            {
                                EaCode = EaCode,
                                EaSrNo = Convert.ToString(EaSrNo)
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
                    "[HRMS].[EmpAccounts_Delete]",
                    new
                    {
                        EaCode = EaCode,
                        EaSrNo = EaSrNo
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
                ParentTable = "HRMS.EMP_ACCOUNTS",
                PrimaryKeyColumn = "EaCode, EaSrNo",
                PrimaryKeyValue = System.Text.Json.JsonSerializer.Serialize(new
                        {
                            EaCode = EaCode,
                            EaSrNo = Convert.ToString(EaSrNo)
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
