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
    public class LoansRepository:ILoansRepository
    {
        private readonly DapperContext _ctx;
        public LoansRepository(DapperContext ctx) => _ctx = ctx;


        #region GetAllAsync
        public async Task<IEnumerable<Loans>> GetAllAsync()
            => await _ctx.Connection.QueryAsync<Loans>
            (
                "[HRMS].[Loans_GetAll]"
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );
        #endregion

        #region GetByIdAsync
        public async Task<Loans?> GetByIdAsync(int LNumber)
            => await _ctx.Connection.QueryFirstOrDefaultAsync<Loans>
            (
                "[HRMS].[Loans_Get]"
                , new { LNumber = LNumber }
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );
        #endregion

        #region AddAsync
        public async Task<CommonResponse> AddAsync(Loans entity)
        {
            var response = new CommonResponse();
            try
            {
                var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
                (
                    "[HRMS].[Loans_Insert]"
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
        public async Task<CommonResponse> UpdateAsync(Loans entity)
        {
            var response = new CommonResponse();
            try
            {
                var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
                (
                   "[HRMS].[Loans_Update]"
                   , entity
                   , commandType: CommandType.StoredProcedure,
                   transaction: _ctx.Transaction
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


        #region DeleteAsync
        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int lNUMBER)
        {
            try
            {
                // 1. Check child records first
                var validationResult = (
                    await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                        "dbo.CheckChildRecords",
                        new
                        {
                            ParentTableName = "HRMS.LOANS",
                            PrimaryKeyValue = Convert.ToString(lNUMBER)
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
                    "[HRMS].[Loans_Delete]",
                    new
                    {
                        lNUMBER = lNUMBER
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
                ParentTable = "HRMS.LOANS",
                PrimaryKeyColumn = "lNUMBER",
                PrimaryKeyValue = Convert.ToString(lNUMBER)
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
