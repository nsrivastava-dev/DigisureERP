//==============================Application@DTOs==============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Master;

#region Finance_TransactionTypeExportRow
public class Finance_TransactionTypeExportRow
{
        [Display(Name = "Tt Code")]
        [ExportColumn(1)]
        public int TtCode { get; set; }
    
        [Display(Name = "Tt Name")]
        [ExportColumn(2)]
        public string TtName { get; set; } = string.Empty;
    
        [Display(Name = "Tt Vch Type")]
        [ExportColumn(3)]
        public string TtVchType { get; set; } = string.Empty;
    
        [Display(Name = "Tt Pymt Recpt")]
        [ExportColumn(4)]
        public bool? TtPymtRecpt { get; set; }
}
#endregion

#region Finance_TransactionTypeLookupDto
public class Finance_TransactionTypeLookupDto
{
    public int? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Finance_TransactionTypeDto        
public class Finance_TransactionTypeDto
{
        public int TtCode { get; set; }
        public string TtName { get; set; } = string.Empty;
        public string TtVchType { get; set; } = string.Empty;
        public bool? TtPymtRecpt { get; set; }
}
#endregion

#region Finance_CreateTransactionTypeDto
public class Finance_CreateTransactionTypeDto
{
        public int TtCode { get; set; }
        public string TtName { get; set; } = string.Empty;
        public string TtVchType { get; set; } = string.Empty;
        public bool? TtPymtRecpt { get; set; }
}
#endregion

#region Finance_UpdateTransactionTypeDto
public class Finance_UpdateTransactionTypeDto
{
        public string TtName { get; set; } = string.Empty;
        public string TtVchType { get; set; } = string.Empty;
        public bool? TtPymtRecpt { get; set; }
}
#endregion        