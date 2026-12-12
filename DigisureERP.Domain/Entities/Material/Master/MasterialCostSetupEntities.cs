namespace DigisureERP.Domain.Entities.Material.Master;


public class Department
{
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string? DepartmentHead { get; set; }
}


public class Section
{
    public string SectionCode { get; set; } = string.Empty;
    public string SectionName { get; set; } = string.Empty;
    public string SectionDepartment { get; set; } = string.Empty;
}


public class Station
{
    public string StationCode { get; set; } = string.Empty;
    public string StationName { get; set; } = string.Empty;
    public string StationSection { get; set; } = string.Empty;
    public string? StationAccountCode { get; set; }
}


public class CCentre
{
    public string CostCentreCode { get; set; } = string.Empty;
    public string CostCentreName { get; set; } = string.Empty;
    public string CostCentreStation { get; set; } = string.Empty;
    public string? CostCentreAccountCode { get; set; }
    public bool? CostCentreCorI { get; set; }
    public short CostCentrePlant { get; set; }
    public bool? CostCentreLocked { get; set; }
    public DateTime? CostCentreStartDate { get; set; }
    public DateTime? CostCentreEndDate { get; set; }
    public short? CostCentreType { get; set; }
    public string? CostCentreOldCode { get; set; }
    public string? CostCentreLongName { get; set; }
    public bool? CostCentreProcess { get; set; }
    public bool? CostCentreStoreAbstract { get; set; }
    public string? CostCentreConsumptionDtlCode { get; set; }
    public short? CostCentreConsumptionCcCode { get; set; }
}

