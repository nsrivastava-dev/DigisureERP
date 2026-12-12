namespace DigisureERP.Domain.Entities.Material.Master;
public class Material_Employee
{
    public string? EmployeeCode { get; set; }
    public string? EmployeeName { get; set; }
    public string? FatherName { get; set; }
    public string? DepartmentCode { get; set; }
    public string? DesignationName { get; set; }=string.Empty;
    public bool IsApprover { get; set; }
    public int? EmployeeType { get; set; }
    public string? EmployeeClass { get; set; }
    public string? HODCode { get; set; }
    public bool Discontinued { get; set; }	
}