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
    public class OtherAdvanceRepository:IOtherAdvanceRepository
    {
        private readonly DapperContext _ctx;
        public OtherAdvanceRepository(DapperContext ctx) => _ctx = ctx;

        #region GetAllAsync
        public async Task<IEnumerable<OtherAdvance>> GetAllAsync()
        {
            var response = await _ctx.Connection.QueryAsync<OtherAdvance>
            (
                "[HRMS].[OtherAdvance_GetAll]"
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );

            return response;
        }

        #endregion


        #region GetByIdAsync
        public async Task<OtherAdvance?> GetByIdAsync(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth)
            => await _ctx.Connection.QueryFirstOrDefaultAsync<OtherAdvance>
            (
                "[HRMS].[OtherAdvance_GetById]"
                , new
                {
                    OaEmployee = OaEmployee,
                    OaType = OaType,
                    OaYear = OaYear,
                    OaHead = OaHead,
                    OaMonth = OaMonth

                }
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );

        #endregion


        #region AddAsync
        public async Task<CommonResponse> AddAsync(OtherAdvance entity)
        {
            var res = new CommonResponse();

            try
            {
                var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                    "[HRMS].[OtherAdvance_Insert]",
                    entity,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction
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

        public async Task<CommonResponse> UpdateAsync(OtherAdvance entity)
        {
            var res = new CommonResponse();

            try
            {
                var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                    "[HRMS].[OtherAdvance_Update]",
                     entity,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction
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

        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth)
        {
            try
            {
                // 1. Check child records first
                var validationResult = (
                    await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                        "dbo.CheckChildRecords",
                        new
                        {
                            ParentTableName = "HRMS.OTHERADVANCE",
                            PrimaryKeyValue = System.Text.Json.JsonSerializer.Serialize(new
                            {
                                OaEmployee = OaEmployee,
                                OaType = OaType,
                                OaYear = OaYear,
                                OaHead = OaHead,
                                OaMonth = OaMonth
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
                    "[HRMS].[OtherAdvance_Update]",
                    new
                    {
                        OaEmployee = OaEmployee,
                        OaType = OaType,
                        OaYear = OaYear,
                        OaHead = OaHead,
                        OaMonth = OaMonth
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
                ParentTable = "HRMS.OTHERADVANCE",
                PrimaryKeyColumn = "OaEmployee, OaType, OaYear, OaHead, OaMonth",
                PrimaryKeyValue = System.Text.Json.JsonSerializer.Serialize(new
                        {
                            OaEmployee = OaEmployee,
                            OaType = OaType,
                            OaYear = OaYear,
                            OaHead = OaHead,
                            OaMonth = OaMonth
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
