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
    public class LoanRecoveryRepository:ILoanRecoveryRepository
    {
        private readonly DapperContext _ctx;
        public LoanRecoveryRepository(DapperContext ctx) => _ctx = ctx;

        #region GetAllAsync
        public async Task<IEnumerable<LoanRecovery>> GetAllAsync()
            => await _ctx.Connection.QueryAsync<LoanRecovery>
            (
                "[HRMS].[LoanRecovery_GetAll]"
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );
        #endregion


        #region GetByIdAsync

        public async Task<LoanRecovery?> GetByIdAsync(int LrNumber, byte LrInstall)
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<LoanRecovery>(
                "[HRMS].[LoanRecovery_GetById]",
                new
                {
                    LrNumber = LrNumber,
                    LrInstall = LrInstall
                },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        #endregion


        #region AddAsync
        public async Task<CommonResponse> AddAsync(LoanRecovery entity)
        {
            var response = new CommonResponse();
            try
            {
                var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
                (
                    "[HRMS].[LoanRecovery_Insert]"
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

        public async Task<CommonResponse> UpdateAsync(LoanRecovery entity)
        {
            var res = new CommonResponse();
            try
            {
                var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                    "[HRMS].[LoanRecovery_Update]",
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
        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int LrNumber, byte LrInstall)
        {
            try
            {
                // 1. Check child records first
                var validationResult = (
                    await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                        "dbo.CheckChildRecords",
                        new
                        {
                            ParentTableName = "HRMS.LOAN_RECOVERY",
                            PrimaryKeyValue = System.Text.Json.JsonSerializer.Serialize(new
                            {
                                LrNumber = Convert.ToString(LrNumber),
                                LrInstall = Convert.ToString(LrInstall)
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
                    "[HRMS].[LoanRecovery_Delete]",
                    new
                    {
                        LrNumber = LrNumber,
                        LrInstall = LrInstall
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
                ParentTable = "HRMS.LOAN_RECOVERY",
                PrimaryKeyColumn = "LrNumber, LrInstall",
                PrimaryKeyValue = System.Text.Json.JsonSerializer.Serialize(new
                        {
                            LrNumber = Convert.ToString(LrNumber),
                            LrInstall = Convert.ToString(LrInstall)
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
