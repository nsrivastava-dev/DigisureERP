//==============================Application@DTOs==============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Master;

#region Finance_BsheetExportRow
public class Finance_BsheetExportRow
{
        [Display(Name = "Bh Code")]
        [ExportColumn(1)]
        public int BhCode { get; set; }
    
        [Display(Name = "Bh Name")]
        [ExportColumn(2)]
        public string BhName { get; set; } = string.Empty;
    
        [Display(Name = "Bh S Date")]
        [ExportColumn(3)]
        public DateTime? BhSDate { get; set; }
    
        [Display(Name = "Bh E Date")]
        [ExportColumn(4)]
        public DateTime? BhEDate { get; set; }
}
#endregion

#region Finance_BsheetLookupDto
public class Finance_BsheetLookupDto
{
    public int? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Finance_BsheetDto        
public class Finance_BsheetDto
{
        public int BhCode { get; set; }
        public string BhName { get; set; } = string.Empty;
        public DateTime? BhSDate { get; set; }
        public DateTime? BhEDate { get; set; }
}
#endregion

#region Finance_CreateBsheetDto
public class Finance_CreateBsheetDto
{
        public int BhCode { get; set; }
        public string BhName { get; set; } = string.Empty;
        public DateTime? BhSDate { get; set; }
        public DateTime? BhEDate { get; set; }
}
#endregion

#region Finance_UpdateBsheetDto
public class Finance_UpdateBsheetDto
{
        public string BhName { get; set; } = string.Empty;
        public DateTime? BhSDate { get; set; }
        public DateTime? BhEDate { get; set; }
}
#endregion        