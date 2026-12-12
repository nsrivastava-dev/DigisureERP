namespace DigisureERP.Application.DTOs.Material.Master;


public class DepartmentDto
{
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string? DepartmentHead { get; set; }
}

public class CreateDepartmentDto
{
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string? DepartmentHead { get; set; }
}

public class UpdateDepartmentDto
{
    public string DepartmentName { get; set; } = string.Empty;
    public string? DepartmentHead { get; set; }
}


public class DepartmentLookupDto
{
    public string Value { get; set; }
    public string Label { get; set; } = string.Empty;
}



public class SectionDto
{
    public string SectionCode { get; set; } = string.Empty;
    public string SectionName { get; set; } = string.Empty;
    public string SectionDepartment { get; set; } = string.Empty;
}

public class CreateSectionDto
{
    public string SectionCode { get; set; } = string.Empty;
    public string SectionName { get; set; } = string.Empty;
    public string SectionDepartment { get; set; } = string.Empty;
}

public class UpdateSectionDto
{
    public string SectionName { get; set; } = string.Empty;
    public string SectionDepartment { get; set; } = string.Empty;
}


public class SectionLookupDto
{
    public string Value { get; set; }
    public string Label { get; set; } = string.Empty;
}



public class StationDto
{
    public string StationCode { get; set; } = string.Empty;
    public string StationName { get; set; } = string.Empty;
    public string StationSection { get; set; } = string.Empty;
    public string? StationAccountCode { get; set; }
}

public class CreateStationDto
{
    public string StationCode { get; set; } = string.Empty;
    public string StationName { get; set; } = string.Empty;
    public string StationSection { get; set; } = string.Empty;
    public string? StationAccountCode { get; set; }
}

public class UpdateStationDto
{

    public string StationName { get; set; } = string.Empty;
    public string StationSection { get; set; } = string.Empty;
    public string? StationAccountCode { get; set; }
}


public class StationLookupDto
{
    public string Value { get; set; }
    public string Label { get; set; } = string.Empty;
}



public class CCentreDto
{
    public string CostCentreCode { get; set; } = string.Empty;
    public string CostCentreName { get; set; } = string.Empty;
    public string CostCentreStation { get; set; } = string.Empty;
    public string? CostCentreAccountCode { get; set; }
    public bool? CostCentreCorI { get; set; }
    public short CostCentrePlant { get; set; }
    public bool? CostCentreLocked { get; set; }
    public string? CostCentreStartDate { get; set; }
    public string? CostCentreEndDate { get; set; }
    public short? CostCentreType { get; set; }
    public string? CostCentreOldCode { get; set; }
    public string? CostCentreLongName { get; set; }
    public bool? CostCentreProcess { get; set; }
    public bool? CostCentreStoreAbstract { get; set; }
    public string? CostCentreConsumptionDtlCode { get; set; }
    public short? CostCentreConsumptionCcCode { get; set; }
}

public class CreateCCentreDto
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

public class UpdateCCentreDto
{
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


public class CCentreLookupDto
{
    public string Value { get; set; }
    public string Label { get; set; } = string.Empty;
}


