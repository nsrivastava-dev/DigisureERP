//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class Department
{
    public string DCode { get; set; } = string.Empty;
    public string DName { get; set; } = string.Empty;
    public int? DManpower { get; set; }
    public string? DHead { get; set; }
    public byte? DLocation { get; set; }
    public string? DAcCode { get; set; }
    public string? DDcHead { get; set; }
    public short? DCcCode { get; set; }
    public bool? DPfDebit { get; set; }
    public string? DFinanceDcHead { get; set; }
    public string? LocationName { get; set; }
}
public class Department_Update
{
    public string DCode { get; set; } = string.Empty;
    public string DName { get; set; } = string.Empty;
    public int? DManpower { get; set; }
    public string? DHead { get; set; }
    public byte? DLocation { get; set; }
    public string? DAcCode { get; set; }
    public string? DDcHead { get; set; }
    public short? DCcCode { get; set; }
    public bool? DPfDebit { get; set; }
    public string? DFinanceDcHead { get; set; }
}