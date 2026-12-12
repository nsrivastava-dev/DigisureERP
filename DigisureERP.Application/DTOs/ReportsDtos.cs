using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.DTOs
{
    #region Report_AccountMaster

    #region Report_AccountMasterListDto
    public class Report_AccountMasterListDto
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string AccountLedgerCode { get; set; } = string.Empty;
        public string AccountLedgerCodeName { get; set; } = string.Empty;
        public string OldCode { get; set; } = string.Empty;
        public string CreationDate { get; set; } = string.Empty;
    }
    #region Request_Report_AccountMasterListDto
    public class Request_Report_AccountMasterListDto
    {
        public string? FromAccount { get; set; }
        public string? ToAccount { get; set; }
        public string? FromLedger { get; set; } 
        public string? ToLedger { get; set; }
        public int RenderingType {  get; set; }
    }
    #endregion

    #endregion

    #endregion

    #region Report_TrialBalance

    #region Request_Report_TrialBalanceDto
    public class Request_Report_TrialBalanceDto
    {
        public string? FromAccount { get; set; }
        public string? ToAccount { get; set; }
        public string? FromLedger { get; set; }
        public string? ToLedger { get; set; }
        public int RenderingType { get; set; }
    }
    #endregion

    #region Report_TrialBalanceDto
    public class Report_TrialBalanceDto
    {                      
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string PartyAddress { get; set; } = string.Empty;
        public string LedgerCode { get; set; } = string.Empty;
        public string LedgerName { get; set; } = string.Empty;
        public string TrialSerial { get; set; } = string.Empty;
        public string BsplHeadDR { get; set; } = string.Empty;
        public string BsplHeadDRName { get; set; } = string.Empty;
        public string BsplHeadCR { get; set; } = string.Empty;
        public string BsplHeadCRName { get; set; } = string.Empty;
        public string COPCode { get; set; } = string.Empty;
        public string COPName { get; set; } = string.Empty;
    }
    #endregion

    #endregion
}
