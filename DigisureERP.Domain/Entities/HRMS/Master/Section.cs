//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class Section
{
        public string SCode { get; set; } = string.Empty;
        public string? SName { get; set; }
        public string? SDepartment { get; set; }
        public int? SManpower { get; set; }
        public bool? SFestivalNotAllowed { get; set; }
        public string? DepartmentName { get; set; }
}
public class Section_Update
{
    public string SCode { get; set; } = string.Empty;
    public string? SName { get; set; }
    public string? SDepartment { get; set; }
    public int? SManpower { get; set; }
    public bool? SFestivalNotAllowed { get; set; }
}