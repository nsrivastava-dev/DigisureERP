using Dapper;
using DigisureERP.Application.Interfaces.Gate.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Activities;
using DigisureERP.Infrastructure.Persistence;
using System.Data;

namespace DigisureERP.Infrastructure.Repositories.Gate.Activities
{
    public class Gate_VisitorRepository : Gate_IVisitorRepository
    {
        private readonly DapperContext _ctx;
    public Gate_VisitorRepository(DapperContext ctx)
        => _ctx = ctx;

        #region GetAllAsync

        public async Task<IEnumerable<Gate_Visitor>> GetAllAsync()
        {
            return await _ctx.Connection.QueryAsync<Gate_Visitor>(
                "[Gate].[Visitor_GetAll]",
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        }

        #endregion

        #region GetByIdAsync

        public async Task<Gate_Visitor?> GetByIdAsync(decimal id)
        {
            return await _ctx.Connection.QueryFirstOrDefaultAsync<Gate_Visitor>(
                "[Gate].[Visitor_Get]",
                new
                {
                    VisitorNumber = id
                },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        }

        #endregion

        #region AddAsync

        public async Task<CommonResponse> AddAsync(Gate_Visitor entity)
        {
            var res = new CommonResponse();

            try
            {
                var resData =
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[Visitor_Insert]",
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

        public async Task<CommonResponse> UpdateAsync(Gate_Visitor entity)
        {
            var res = new CommonResponse();

            try
            {
                var resData =
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[Visitor_Update]",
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

        public async Task<CommonResponse> DeleteAsync(decimal id)
        {
            var res = new CommonResponse();

            try
            {
                var resData =
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[Visitor_Delete]",
                        new
                        {
                            VisitorNumber = id
                        },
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
