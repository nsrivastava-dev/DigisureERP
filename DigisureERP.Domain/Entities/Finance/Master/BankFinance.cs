//==============================Domain@Entities===============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Finance.Master;
public class BankFinance
{
        public int BCode { get; set; }
        public string BName { get; set; } = string.Empty;
        public string? BAcCode { get; set; }
        public string? BSalesBankCode { get; set; }
        public bool? BCcAccount { get; set; }
        public decimal? BCcLimit { get; set; }
        public bool? BLock { get; set; }
        public decimal? BOpBal { get; set; }
        public bool? BDbCr { get; set; }
        public int? BChequeNameTop { get; set; }
        public int? BChequeNameLeft { get; set; }
        public int? BChequeNameLength { get; set; }
        public int? BChequeDateTop { get; set; }
        public int? BChequeDateLeft { get; set; }
        public int? BChequeDateLength { get; set; }
        public int? BChequeAmtTop { get; set; }
        public int? BChequeAmtLeft { get; set; }
        public int? BChequeAmtLength { get; set; }
        public int? BChequeAmtWordsTop { get; set; }
        public int? BChequeAmtWordsLeft { get; set; }
        public int? BChequeAmtWordsLength { get; set; }
        public int? BAcpayeeTop { get; set; }
        public int? BAcpayeeLeft { get; set; }
        public int? BAcPayeeLeft2 { get; set; }
        public int? BAcCodeTop { get; set; }
        public int? BAcCodeLeft { get; set; }
        public int? BAcCodeLen { get; set; }
        public int? BFtr1Top { get; set; }
        public int? BFtr1Left { get; set; }
        public int? BFtr1Len { get; set; }
        public int? BFtr2Top { get; set; }
        public int? BFtr2Left { get; set; }
        public int? BFtr2Len { get; set; }
        public int? BFtr3Top { get; set; }
        public int? BFtr3Left { get; set; }
        public int? BFtr3Len { get; set; }
        public string? BAcnumber { get; set; }
        public string? BRtgsDebitAcCode { get; set; }
        public string? BAddress1 { get; set; }
        public string? BAddress2 { get; set; }
        public string? BAddress3 { get; set; }
        public int? BChqdateGap { get; set; }
}