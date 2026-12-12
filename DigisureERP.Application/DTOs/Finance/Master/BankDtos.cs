//==============================Application@DTOs==============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Master;

#region Finance_BankExportRow
public class Finance_BankExportRow
{
        [Display(Name = "B Code")]
        [ExportColumn(1)]
        public int BCode { get; set; }
    
        [Display(Name = "B Name")]
        [ExportColumn(2)]
        public string BName { get; set; } = string.Empty;
    
        [Display(Name = "B Ac Code")]
        [ExportColumn(3)]
        public string? BAcCode { get; set; }
    
        [Display(Name = "B Cc Account")]
        [ExportColumn(4)]
        public bool? BCcAccount { get; set; }
    
        [Display(Name = "B Cc Limit")]
        [ExportColumn(5)]
        public decimal? BCcLimit { get; set; }
    
        [Display(Name = "B Lock")]
        [ExportColumn(6)]
        public bool? BLock { get; set; }
    
        [Display(Name = "B Op Bal")]
        [ExportColumn(7)]
        public decimal? BOpBal { get; set; }
    
        [Display(Name = "B Db Cr")]
        [ExportColumn(8)]
        public bool? BDbCr { get; set; }
    
        [Display(Name = "B Cheque Name Top")]
        [ExportColumn(9)]
        public int? BChequeNameTop { get; set; }
    
        [Display(Name = "B Cheque Name Left")]
        [ExportColumn(10)]
        public int? BChequeNameLeft { get; set; }
    
        [Display(Name = "B Cheque Name Length")]
        [ExportColumn(11)]
        public int? BChequeNameLength { get; set; }
    
        [Display(Name = "B Cheque Date Top")]
        [ExportColumn(12)]
        public int? BChequeDateTop { get; set; }
    
        [Display(Name = "B Cheque Date Left")]
        [ExportColumn(13)]
        public int? BChequeDateLeft { get; set; }
    
        [Display(Name = "B Cheque Date Length")]
        [ExportColumn(14)]
        public int? BChequeDateLength { get; set; }
    
        [Display(Name = "B Cheque Amt Top")]
        [ExportColumn(15)]
        public int? BChequeAmtTop { get; set; }
    
        [Display(Name = "B Cheque Amt Left")]
        [ExportColumn(16)]
        public int? BChequeAmtLeft { get; set; }
    
        [Display(Name = "B Cheque Amt Length")]
        [ExportColumn(17)]
        public int? BChequeAmtLength { get; set; }
    
        [Display(Name = "B Cheque Amt Words Top")]
        [ExportColumn(18)]
        public int? BChequeAmtWordsTop { get; set; }
    
        [Display(Name = "B Cheque Amt Words Left")]
        [ExportColumn(19)]
        public int? BChequeAmtWordsLeft { get; set; }
    
        [Display(Name = "B Cheque Amt Words Length")]
        [ExportColumn(20)]
        public int? BChequeAmtWordsLength { get; set; }
    
        [Display(Name = "B Acpayee Top")]
        [ExportColumn(21)]
        public int? BAcpayeeTop { get; set; }
    
        [Display(Name = "B Acpayee Left")]
        [ExportColumn(22)]
        public int? BAcpayeeLeft { get; set; }
    
        [Display(Name = "B Ac Payee Left2")]
        [ExportColumn(23)]
        public int? BAcPayeeLeft2 { get; set; }
    
        [Display(Name = "B Ac Code Top")]
        [ExportColumn(24)]
        public int? BAcCodeTop { get; set; }
    
        [Display(Name = "B Ac Code Left")]
        [ExportColumn(25)]
        public int? BAcCodeLeft { get; set; }
    
        [Display(Name = "B Ac Code Len")]
        [ExportColumn(26)]
        public int? BAcCodeLen { get; set; }
    
        [Display(Name = "B Ftr1 Top")]
        [ExportColumn(27)]
        public int? BFtr1Top { get; set; }
    
        [Display(Name = "B Ftr1 Left")]
        [ExportColumn(28)]
        public int? BFtr1Left { get; set; }
    
        [Display(Name = "B Ftr1 Len")]
        [ExportColumn(29)]
        public int? BFtr1Len { get; set; }
    
        [Display(Name = "B Ftr2 Top")]
        [ExportColumn(30)]
        public int? BFtr2Top { get; set; }
    
        [Display(Name = "B Ftr2 Left")]
        [ExportColumn(31)]
        public int? BFtr2Left { get; set; }
    
        [Display(Name = "B Ftr2 Len")]
        [ExportColumn(32)]
        public int? BFtr2Len { get; set; }
    
        [Display(Name = "B Ftr3 Top")]
        [ExportColumn(33)]
        public int? BFtr3Top { get; set; }
    
        [Display(Name = "B Ftr3 Left")]
        [ExportColumn(34)]
        public int? BFtr3Left { get; set; }
    
        [Display(Name = "B Ftr3 Len")]
        [ExportColumn(35)]
        public int? BFtr3Len { get; set; }
    
        [Display(Name = "B Acnumber")]
        [ExportColumn(36)]
        public string? BAcnumber { get; set; }
    
        [Display(Name = "B Rtgs Debit Ac Code")]
        [ExportColumn(37)]
        public string? BRtgsDebitAcCode { get; set; }
    
        [Display(Name = "B Address1")]
        [ExportColumn(38)]
        public string? BAddress1 { get; set; }
    
        [Display(Name = "B Address2")]
        [ExportColumn(39)]
        public string? BAddress2 { get; set; }
    
        [Display(Name = "B Address3")]
        [ExportColumn(40)]
        public string? BAddress3 { get; set; }
    
        [Display(Name = "B Chqdate Gap")]
        [ExportColumn(41)]
        public int? BChqdateGap { get; set; }
}
#endregion

#region Finance_BankLookupDto
public class Finance_BankLookupDto
{
    public int? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Finance_BankDto        
public class Finance_BankDto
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
#endregion

#region Finance_CreateBankDto
public class Finance_CreateBankDto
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
#endregion

#region Finance_UpdateBankDto
public class Finance_UpdateBankDto
{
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
#endregion        