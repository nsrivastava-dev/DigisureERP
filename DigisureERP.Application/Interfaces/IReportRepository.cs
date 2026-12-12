using DigisureERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Interfaces
{
    public interface IReportRepository
    {
        Task<IEnumerable<Report_AccountMasterList>> GetAccountMasterListReportAsync(Request_Report_AccountMasterList request);

        #region TrialBalance
        Task<IEnumerable<Report_TrialBalance>> GetTrialBalanceReportAsync(Request_Report_TrialBalance request);
        #endregion
    }
}
