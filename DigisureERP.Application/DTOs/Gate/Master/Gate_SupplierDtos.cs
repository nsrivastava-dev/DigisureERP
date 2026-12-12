namespace DigisureERP.Application.DTOs.Gate.Master;

#region SupplierDto
public class Gate_SupplierDto
{
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Phone { get; set; }
    public byte? SupplierType { get; set; }
    public bool? Lock { get; set; }
    public string? CompanyTinNumber { get; set; }
    public string? SupplierPinCode { get; set; }
    public string? GSTIN { get; set; }
}
#endregion

#region CreateSupplierDto
public class Gate_CreateSupplierDto
{
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Phone { get; set; }
    public byte? SupplierType { get; set; }
    public bool? Lock { get; set; }
    public string? CompanyTinNumber { get; set; }
    public string? SupplierPinCode { get; set; }
    public string? GSTIN { get; set; }
}
#endregion

#region UpdateSupplierDto
public class Gate_UpdateSupplierDto
{
    public string? SupplierCode { get; set; }
    public string? SupplierName { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Phone { get; set; }
    public byte? SupplierType { get; set; }
    public bool? Lock { get; set; }
    public string? CompanyTinNumber { get; set; }
    public string? SupplierPinCode { get; set; }
    public string? GSTIN { get; set; }
}
#endregion