using Dapper;
using DigisureERP.Application.Interfaces.Gate.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Master;
using DigisureERP.Infrastructure.Persistence;
using System.Data;

namespace DigisureERP.Infrastructure.Repositories.Gate.Master
{
    public class Gate_EmployeeRepository : Gate_IEmployeeRepository
    {
        private readonly DapperContext _ctx;

        public Gate_EmployeeRepository(DapperContext ctx)
            => _ctx = ctx;

        #region GetAllAsync
        public async Task<IEnumerable<Gate_Employee>> GetAllAsync()
            => await _ctx.Connection.QueryAsync<Gate_Employee>(
                "[Gate].[Employee_GetAll]",
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        #endregion

        #region GetByIdAsync
        public async Task<Gate_Employee?> GetByIdAsync(string id)
            => await _ctx.Connection.QueryFirstOrDefaultAsync<Gate_Employee>(
                "[Gate].[Employee_Get]",
                new { EmployeeCode = id },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        #endregion

        #region AddAsync
        public async Task<CommonResponse> AddAsync(Gate_Employee entity)
        {
            var res = new CommonResponse();

            try
            {
                var resData =
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[Employee_Insert]",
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
        public async Task<CommonResponse> UpdateAsync(Gate_Employee entity)
        {
            var res = new CommonResponse();

            try
            {
                var resData =
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[Employee_Update]",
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
        public async Task<CommonResponse> DeleteAsync(string id)
        {
            var res = new CommonResponse();

            try
            {
                var resData =
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[Employee_Delete]",
                        new { EmployeeCode = id },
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
    }
}