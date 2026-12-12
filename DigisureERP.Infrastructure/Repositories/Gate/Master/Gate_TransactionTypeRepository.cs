using Dapper;
using DigisureERP.Application.Interfaces.Gate.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Master;
using DigisureERP.Infrastructure.Persistence;
using System.Data;

namespace DigisureERP.Infrastructure.Repositories.Gate.Master
{
    public class Gate_TransactionTypeRepository : Gate_ITransactionTypeRepository
    {
        private readonly DapperContext _ctx;

        public Gate_TransactionTypeRepository(DapperContext ctx)
            => _ctx = ctx;

        #region GetAllAsync
        public async Task<IEnumerable<Gate_TransactionType>> GetAllAsync()
            => await _ctx.Connection.QueryAsync<Gate_TransactionType>(
                "[Gate].[TranType_GetAll]",
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        #endregion

        #region GetByIdAsync
        public async Task<Gate_TransactionType?> GetByIdAsync(string id)
            => await _ctx.Connection.QueryFirstOrDefaultAsync<Gate_TransactionType>(
                "[Gate].[TranType_Get]",
                new { TranTypeCode = id },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        #endregion

        #region AddAsync
        public async Task<CommonResponse> AddAsync(Gate_TransactionType entity)
        {
            var res = new CommonResponse();

            try
            {
                var resData = 
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[TranType_Insert]",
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
        public async Task<CommonResponse> UpdateAsync(Gate_TransactionType entity)
        {
            var res = new CommonResponse();

            try
            {
                var resData =
                    await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                        "[Gate].[TranType_Update]",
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
                        "[Gate].[TranType_Delete]",
                        new { TranTypeCode = id },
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