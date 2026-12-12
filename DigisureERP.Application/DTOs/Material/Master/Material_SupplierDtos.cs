//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Material.Master;

#region Material_SupplierExportRow
public class Material_SupplierExportRow
{

    [Display(Name = "Supplier Code")]
    [ExportColumn(1)]
    public string? SpCode { get; set; }

    [Display(Name = "Supplier Name")]
    [ExportColumn(2)]
    public string? SpName { get; set; }

    [Display(Name = "Permanent Addredd")]
    [ExportColumn(3)]
    public string? SpPrAdd { get; set; }

}
#endregion

#region Material_SupplierLookupDto
public class Material_SupplierLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Material_SupplierDto        
public class Material_SupplierDto
{
        public string SpCode { get; set; } = string.Empty;
        public string? SpName { get; set; }
        public string? SpPrAdd { get; set; }
        public string? SpScAdd { get; set; }
        public string? SpCity { get; set; }
        public string? SpState { get; set; }
        public string? SpPin { get; set; }
        public string? SpPhone1 { get; set; }
        public string? SpPhone2 { get; set; }
        public string? SpPhone3 { get; set; }
        public string? SpFax { get; set; }
        public string? SpEmail { get; set; }
        public string? SpAcode { get; set; }
        public string? SpUpttno { get; set; }
        public string? SpCstno { get; set; }
        public string? SpEccno { get; set; }
        public string? SpRange { get; set; }
        public string? SpContPer { get; set; }
        public short? SpType { get; set; }
        public string? SpNarr { get; set; }
        public int? SpCrPeriod { get; set; }
        public short? SpCategory { get; set; }
        public string? SpClass { get; set; }
        public bool? SpLock { get; set; }
        public string? SpOldCode { get; set; }
        public string? SpRegion { get; set; }
        public string? NewCode { get; set; }
        public string? SpTinNo { get; set; }
        public bool? SpInternal { get; set; }
        public string? SpServiceTAXNo { get; set; }
        public string? SpDetailCode { get; set; }
        public short? SpCcCode { get; set; }
        public string? SpStateCode { get; set; }
        public string? SpRetainAcCode { get; set; }
        public string? SpContactPerson { get; set; }
        public string? SpContactPersonPh { get; set; }
        public bool? SpRevChgApplicable { get; set; }
        public string? SpGstin { get; set; }
        public bool? SpComposition { get; set; }
        public bool? SpDeclarationReceived { get; set; }
        public bool? SpDoubleTdsRate { get; set; }
        public bool? SpTurnOver10Cr { get; set; }
        public byte? SpInvitationEmailStatus { get; set; }
        public byte? SpVendorApprovalStatus { get; set; }
        public string? SpPanno { get; set; }
        public string? SpCinNo { get; set; }
        public string? SpAadharNo { get; set; }
        public string? SpBankName { get; set; }
        public string? SpBankAcNo { get; set; }
        public string? SpIfscCode { get; set; }
        public bool? SpMsme { get; set; }
}
#endregion

#region Material_CreateSupplierDto
public class Material_CreateSupplierDto
{
        public string SpCode { get; set; } = string.Empty;
        public string? SpName { get; set; }
        public string? SpPrAdd { get; set; }
        public string? SpScAdd { get; set; }
        public string? SpCity { get; set; }
        public string? SpState { get; set; }
        public string? SpPin { get; set; }
        public string? SpPhone1 { get; set; }
        public string? SpPhone2 { get; set; }
        public string? SpPhone3 { get; set; }
        public string? SpFax { get; set; }
        public string? SpEmail { get; set; }
        public string? SpAcode { get; set; }
        public string? SpUpttno { get; set; }
        public string? SpCstno { get; set; }
        public string? SpEccno { get; set; }
        public string? SpRange { get; set; }
        public string? SpContPer { get; set; }
        public short? SpType { get; set; }
        public string? SpNarr { get; set; }
        public int? SpCrPeriod { get; set; }
        public short? SpCategory { get; set; }
        public string? SpClass { get; set; }
        public bool? SpLock { get; set; }
        public string? SpOldCode { get; set; }
        public string? SpRegion { get; set; }
        public string? NewCode { get; set; }
        public string? SpTinNo { get; set; }
        public bool? SpInternal { get; set; }
        public string? SpServiceTAXNo { get; set; }
        public string? SpDetailCode { get; set; }
        public short? SpCcCode { get; set; }
        public string? SpStateCode { get; set; }
        public string? SpRetainAcCode { get; set; }
        public string? SpContactPerson { get; set; }
        public string? SpContactPersonPh { get; set; }
        public bool? SpRevChgApplicable { get; set; }
        public string? SpGstin { get; set; }
        public bool? SpComposition { get; set; }
        public bool? SpDeclarationReceived { get; set; }
        public bool? SpDoubleTdsRate { get; set; }
        public bool? SpTurnOver10Cr { get; set; }
        public byte? SpInvitationEmailStatus { get; set; }
        public byte? SpVendorApprovalStatus { get; set; }
        public string? SpPanno { get; set; }
        public string? SpCinNo { get; set; }
        public string? SpAadharNo { get; set; }
        public string? SpBankName { get; set; }
        public string? SpBankAcNo { get; set; }
        public string? SpIfscCode { get; set; }
        public bool? SpMsme { get; set; }
}
#endregion

#region Material_UpdateSupplierDto
public class Material_UpdateSupplierDto
{
        public string? SpName { get; set; }
        public string? SpPrAdd { get; set; }
        public string? SpScAdd { get; set; }
        public string? SpCity { get; set; }
        public string? SpState { get; set; }
        public string? SpPin { get; set; }
        public string? SpPhone1 { get; set; }
        public string? SpPhone2 { get; set; }
        public string? SpPhone3 { get; set; }
        public string? SpFax { get; set; }
        public string? SpEmail { get; set; }
        public string? SpAcode { get; set; }
        public string? SpUpttno { get; set; }
        public string? SpCstno { get; set; }
        public string? SpEccno { get; set; }
        public string? SpRange { get; set; }
        public string? SpContPer { get; set; }
        public short? SpType { get; set; }
        public string? SpNarr { get; set; }
        public int? SpCrPeriod { get; set; }
        public short? SpCategory { get; set; }
        public string? SpClass { get; set; }
        public bool? SpLock { get; set; }
        public string? SpOldCode { get; set; }
        public string? SpRegion { get; set; }
        public string? NewCode { get; set; }
        public string? SpTinNo { get; set; }
        public bool? SpInternal { get; set; }
        public string? SpServiceTAXNo { get; set; }
        public string? SpDetailCode { get; set; }
        public short? SpCcCode { get; set; }
        public string? SpStateCode { get; set; }
        public string? SpRetainAcCode { get; set; }
        public string? SpContactPerson { get; set; }
        public string? SpContactPersonPh { get; set; }
        public bool? SpRevChgApplicable { get; set; }
        public string? SpGstin { get; set; }
        public bool? SpComposition { get; set; }
        public bool? SpDeclarationReceived { get; set; }
        public bool? SpDoubleTdsRate { get; set; }
        public bool? SpTurnOver10Cr { get; set; }
        public byte? SpInvitationEmailStatus { get; set; }
        public byte? SpVendorApprovalStatus { get; set; }
        public string? SpPanno { get; set; }
        public string? SpCinNo { get; set; }
        public string? SpAadharNo { get; set; }
        public string? SpBankName { get; set; }
        public string? SpBankAcNo { get; set; }
        public string? SpIfscCode { get; set; }
        public bool? SpMsme { get; set; }
}
#endregion        