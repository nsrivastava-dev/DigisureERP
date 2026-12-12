using System.Data;
using Dapper;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories.Finance.Activities;

public class BankReconciliationRepository : IBankReconciliationRepository
{
    private readonly DapperContext _ctx;
    public BankReconciliationRepository(DapperContext ctx) => _ctx = ctx;

    #region AutoProcessAsync
    public async Task<CommonResponse> AutoProcessAsync(BankRecoAutoProcessDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var p = new DynamicParameters();
            p.Add("BsBank",      dto.BsBank);
            p.Add("AccountCode", dto.AccountCode);
            p.Add("AsOnDate",    dto.AsOnDate);
            p.Add("FromDate",    dto.FromDate);
            p.Add("ToDate",      dto.ToDate);
            p.Add("PostedOnly",  dto.PostedOnly);
            p.Add("ShowContra",  dto.ShowContra);
            p.Add("MatchTypes",  dto.MatchTypes);

            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[BankReconciliation_AutoProcess]", p,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction,
                commandTimeout: 300);

            if (resData != null) { res.Success = resData.Success; res.Message = resData.Message; res.Code = resData.Code; }
        }
        catch (Exception ex) { res.Success = false; res.Message = ex.Message; res.Code = "999"; }
        return res;
    }
    #endregion

    #region GetVouchersAsync
    public async Task<IEnumerable<BankRecoVoucherRow>> GetVouchersAsync(BankRecoGetVouchersDto dto)
    {
        var p = new DynamicParameters();
        p.Add("BsBank",       dto.BsBank);
        p.Add("AccountCode",  dto.AccountCode);
        p.Add("FromDate",     dto.FromDate);
        p.Add("ToDate",       dto.ToDate);
        p.Add("PostedOnly",   dto.PostedOnly);
        p.Add("TagFilter",    dto.TagFilter);
        p.Add("ChequeMode",   dto.ChequeMode);
        p.Add("ChequeSingle", dto.ChequeSingle);
        p.Add("ChequeFrom",   dto.ChequeFrom);
        p.Add("ChequeTo",     dto.ChequeTo);
        p.Add("OrderBy",      dto.OrderBy);

        return await _ctx.Connection.QueryAsync<BankRecoVoucherRow>(
            "[Finance].[BankReconciliation_GetVouchers]", p,
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);
    }
    #endregion

    #region GetBankStatementsAsync
    public async Task<IEnumerable<BankRecoBsRow>> GetBankStatementsAsync(BankRecoGetBankStatementsDto dto)
    {
        var p = new DynamicParameters();
        p.Add("BsBank",       dto.BsBank);
        p.Add("FromDate",     dto.FromDate);
        p.Add("ToDate",       dto.ToDate);
        p.Add("ChequeMode",   dto.ChequeMode);
        p.Add("ChequeSingle", dto.ChequeSingle);
        p.Add("ChequeFrom",   dto.ChequeFrom);
        p.Add("ChequeTo",     dto.ChequeTo);
        p.Add("OrderBy",      dto.OrderBy);

        return await _ctx.Connection.QueryAsync<BankRecoBsRow>(
            "[Finance].[BankReconciliation_GetBankStatements]", p,
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);
    }
    #endregion

    #region ManualTagAsync
    public async Task<CommonResponse> ManualTagAsync(BankRecoManualTagDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var dt = new DataTable();
            dt.Columns.Add("VD_TYPE",       typeof(string));
            dt.Columns.Add("VD_NUMBER",     typeof(long));
            dt.Columns.Add("VD_SR_NO",      typeof(int));
            dt.Columns.Add("VD_DATAPERIOD", typeof(int));

            foreach (var l in dto.Lines)
                dt.Rows.Add(l.VdType, l.VdNumber, l.VdSrNo, l.VdDataperiod);

            var p = new DynamicParameters();
            p.Add("BsBank",  dto.BsBank);
            p.Add("BsDate",  dto.BsDate);
            p.Add("BsSrNo",  dto.BsSrNo);
            p.Add("Lines",   dt.AsTableValuedParameter("Finance.BankRecoManualTagType"));

            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[BankReconciliation_ManualTag]", p,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);

            if (resData != null) { res.Success = resData.Success; res.Message = resData.Message; res.Code = resData.Code; }
        }
        catch (Exception ex) { res.Success = false; res.Message = ex.Message; res.Code = "999"; }
        return res;
    }
    #endregion

    #region GetStatementAsync
    public async Task<BankRecoStatementResult> GetStatementAsync(BankRecoStatementDto dto)
    {
        var p = new DynamicParameters();
        p.Add("@BsBank",      dto.BsBank);
        p.Add("@AccountCode", dto.AccountCode);
        p.Add("@FromDate",    dto.FromDate.Date);
        p.Add("@ToDate",      dto.ToDate.Date);
        p.Add("@PostedOnly",  dto.PostedOnly);
        p.Add("@ShowContra",  dto.ShowContra);

        using var multi = await _ctx.Connection.QueryMultipleAsync(
            "[Finance].[BankReconciliation_GetStatement]", p,
            commandType: CommandType.StoredProcedure,
            commandTimeout: 120);

        var result = new BankRecoStatementResult();
        for (int i = 0; i < 6; i++)
        {
            var rows = (await multi.ReadAsync<BankRecoStatementRow>()).ToList();
            result.Rows.AddRange(rows);
        }
        result.Summary = await multi.ReadFirstOrDefaultAsync<BankRecoStatementSummary>();
        return result;
    }
    #endregion
}
