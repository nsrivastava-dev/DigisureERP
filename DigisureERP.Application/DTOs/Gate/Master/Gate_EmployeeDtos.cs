namespace DigisureERP.Application.DTOs.Gate.Master;

#region EmployeeDto
public class Gate_EmployeeDto
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string? Designation { get; set; }
    public bool? Lock { get; set; }
    public string? WindowsUser { get; set; }
}
#endregion

#region CreateEmployeeDto
public class Gate_CreateEmployeeDto
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string? Designation { get; set; }
    public bool? Lock { get; set; }
    public string? WindowsUser { get; set; }
}
#endregion

#region UpdateEmployeeDto
public class Gate_UpdateEmployeeDto
{
    public string? EmployeeCode { get; set; }
    public string? EmployeeName { get; set; }
    public string? Designation { get; set; }
    public bool? Lock { get; set; }
    public string? WindowsUser { get; set; }
}
#endregion