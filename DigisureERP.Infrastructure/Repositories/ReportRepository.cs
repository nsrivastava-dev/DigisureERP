using Dapper;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Infrastructure.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly DapperContext _ctx;

        public ReportRepository(DapperContext ctx) => _ctx = ctx;
        public async Task<IEnumerable<Report_AccountMasterList>> GetAccountMasterListReportAsync(Request_Report_AccountMasterList request)
        {
            const string sql = "Report_AccountMasterList";
            return await _ctx.Connection.QueryAsync<Report_AccountMasterList>(sql,param: new
            {
                FromAccount = request.FromAccount,
                ToAccount = request.ToAccount,
                FromLedger = request.FromLedger,
                ToLedger = request.ToLedger,    
            },transaction: _ctx.Transaction, null,commandType:System.Data.CommandType.StoredProcedure);
        }


        #region TrialBalance
        public async Task<IEnumerable<Report_TrialBalance>> GetTrialBalanceReportAsync(Request_Report_TrialBalance request)
        {
            const string sql = "Report_TrialBalance";
            return await _ctx.Connection.QueryAsync<Report_TrialBalance>(sql, param: new
            {
                FromAccount = request.FromAccount,
                ToAccount = request.ToAccount,
                FromLedger = request.FromLedger,
                ToLedger = request.ToLedger,
            }, transaction: _ctx.Transaction, null, commandType: System.Data.CommandType.StoredProcedure);
        }
        #endregion
    }
}
