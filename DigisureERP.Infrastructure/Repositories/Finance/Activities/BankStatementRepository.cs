using System.Data;
using Dapper;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories.Finance.Activities;

public class BankStatementRepository : IBankStatementRepository
{
    private readonly DapperContext _ctx;
    public BankStatementRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<BankStatement>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<BankStatement>(
               "[Finance].[BankStatement_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);

    #endregion

    #region GetByIdAsync
    public async Task<BankStatement?> GetByIdAsync(int bsBank, DateTime bsDate, int bsSrNo)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<BankStatement>(
               "[Finance].[BankStatement_Get]",
               new
               { 
                   BsBank = bsBank,
                   BsDate = bsDate, 
                   BsSrNo = bsSrNo
               },
               commandType: CommandType.StoredProcedure, transaction: _ctx.Transaction);

    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(BankStatement entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[BankStatement_Insert]", entity, commandType: CommandType.StoredProcedure,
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
    public async Task<CommonResponse> UpdateAsync(BankStatement entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[BankStatement_Update]", entity, commandType: CommandType.StoredProcedure,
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

    #region BulkImportAsync
    public async Task<CommonResponse> BulkImportAsync(int bsBank, DateTime fromDate, DateTime toDate, IEnumerable<BankStatementImportRowDto> rows)
    {
        var res = new CommonResponse();
        try
        {
            var dt = new DataTable();
            dt.Columns.Add("BS_DATE",        typeof(DateTime));
            dt.Columns.Add("BS_AMOUNT",      typeof(decimal));
            dt.Columns.Add("BS_DB_CR",       typeof(bool));
            dt.Columns.Add("BS_CHQ_NO",      typeof(string));
            dt.Columns.Add("BS_DESCRIPTION", typeof(string));
            dt.Columns.Add("BS_VALUE_DT",    typeof(DateTime));

            foreach (var r in rows)
                dt.Rows.Add(r.BsDate, r.BsAmount, r.BsDbCr,
                    (object?)r.BsChqNo      ?? DBNull.Value,
                    (object?)r.BsDescription ?? DBNull.Value,
                    r.BsValueDt.HasValue ? (object)r.BsValueDt.Value : DBNull.Value);

            var p = new DynamicParameters();
            p.Add("BsBank",   bsBank);
            p.Add("FromDate", fromDate);
            p.Add("ToDate",   toDate);
            p.Add("Rows",     dt.AsTableValuedParameter("Finance.BankStatementImportType"));

            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[BankStatement_BulkImport]", p,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);

            if (resData != null) { res.Success = resData.Success; res.Message = resData.Message; res.Code = resData.Code; }
        }
        catch (Exception ex) { res.Success = false; res.Message = ex.Message; res.Code = "999"; }
        return res;
    }
    #endregion

    #region DeleteAsync

    public async Task<CommonResponse> DeleteAsync(int bsBank, DateTime bsDate, int bsSrNo)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[BankStatement_Delete]",
                new 
                {
                    BsBank = bsBank,
                    BsDate = bsDate,
                    BsSrNo = bsSrNo
                },
                commandType: CommandType.StoredProcedure, transaction: _ctx.Transaction);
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
