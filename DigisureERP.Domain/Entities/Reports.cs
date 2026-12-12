using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities
{
    public class Report_AccountMasterList
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string AccountLedgerCode { get; set; } = string.Empty;
        public string AccountLedgerCodeName { get; set; } = string.Empty;
        public string OldCode { get; set; } = string.Empty;
        public string CreationDate { get; set; } = string.Empty;
    }
    public class Request_Report_AccountMasterList
    {
        public string FromAccount { get; set; } = string.Empty;
        public string ToAccount { get; set; } = string.Empty;
        public string FromLedger { get; set; } = string.Empty;
        public string ToLedger { get; set; } = string.Empty;
       
    }

    #region TrialBalance
    public class Request_Report_TrialBalance
    {
        public string? FromAccount { get; set; }
        public string? ToAccount { get; set; }
        public string? FromLedger { get; set; }
        public string? ToLedger { get; set; }
        public int RenderingType { get; set; }
    }
    public class Report_TrialBalance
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
}
