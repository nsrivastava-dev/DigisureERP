//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.DTOs.Sales.Master;

#region Sales_PartyDto        
public class Sales_PartyDto
{
        public int PCode { get; set; }
        public string? PName { get; set; }
        public string? PPrAdd { get; set; }
        public string? PScAdd { get; set; }
        public string? PAcCode { get; set; }
        public string? PCity { get; set; }
        public string? PState { get; set; }
        public string PType { get; set; } = string.Empty;
        public decimal? PCommRate { get; set; }
        public bool? PLock { get; set; }
        public string? PEccNo { get; set; }
        public bool? PInternal { get; set; }
        public bool? PRateType { get; set; }
        public bool? PCreditSale { get; set; }
        public string? PUpttNo { get; set; }
        public DateTime? PUpttDate { get; set; }
        public string? PCstNo { get; set; }
        public DateTime? PCstDate { get; set; }
        public string? PForm19No { get; set; }
        public DateTime? PForm19Date { get; set; }
        public byte? PClass { get; set; }
        public decimal? PTdsRate { get; set; }
        public decimal? PCommRateBag { get; set; }
        public string? PTInNo { get; set; }
        public string? PPhoneNo { get; set; }
        public string? PMobNo { get; set; }
        public decimal? PCreditAmountLimit { get; set; }
        public byte? PCreditDaysLimit { get; set; }
        public string? PPanNumber { get; set; }
        public decimal? POldAccode { get; set; }
        public string? PDltHead { get; set; }
        public short? PCcCODE { get; set; }
        public bool? PStaxApply { get; set; }
        public short? PDistance { get; set; }
        public byte? PDefaultSaleType { get; set; }
        public byte? PDefaultTaxType { get; set; }
        public decimal? PDefaultFrieghtRate { get; set; }
        public string? PVatno { get; set; }
        //public string? PCstno { get; set; }
        public short? PStateCode { get; set; }
        public decimal? PBrate { get; set; }
        public int? PSapPoNo { get; set; }
        public DateTime? PSapPoDate { get; set; }
        public string? PGstin { get; set; }
        //public int? PStatecode { get; set; }
        public bool? PForceTcs { get; set; }
        public bool? PTcsNotApplicable { get; set; }
        public string? PTcsAc { get; set; }
        public byte? PVerificationStatus { get; set; }
        public string? PVerifiedLegalName { get; set; }
        public string? PVerifiedTradeName { get; set; }
        public string? PVerifiedAddress1 { get; set; }
        public string? PVerifiedAddress2 { get; set; }
        public string? PVerifiedAddress3 { get; set; }
        public string? PVerifiedAddress4 { get; set; }
        public string? PVerifiedLocation { get; set; }
        public string? PVerifiedStateCode { get; set; }
        public string? PVerifiedPinCode { get; set; }
        public string? PVerifiedTaxType { get; set; }
        public string? PVerifiedStatus { get; set; }
        public bool? PTurnOver10Cr { get; set; }
        public bool? PDoubleTdsRate { get; set; }
        public bool? PDeclarationReceived { get; set; }
        public string? PIecCode { get; set; }
        public string? PArnNo { get; set; }
        public string? PEmailId { get; set; }
        public string? PPartyType { get; set; }
        public string? PAuthPersonName { get; set; }
        public string? PAuthPersonDesig { get; set; }
}
#endregion

#region Sales_CreatePartyDto
public class Sales_CreatePartyDto
{
        public int PCode { get; set; }
        public string? PName { get; set; }
        public string? PPrAdd { get; set; }
        public string? PScAdd { get; set; }
        public string? PAcCode { get; set; }
        public string? PCity { get; set; }
        public string? PState { get; set; }
        public string PType { get; set; } = string.Empty;
        public decimal? PCommRate { get; set; }
        public bool? PLock { get; set; }
        public string? PEccNo { get; set; }
        public bool? PInternal { get; set; }
        public bool? PRateType { get; set; }
        public bool? PCreditSale { get; set; }
        public string? PUpttNo { get; set; }
        public DateTime? PUpttDate { get; set; }
        public string? PCstNo { get; set; }
        public DateTime? PCstDate { get; set; }
        public string? PForm19No { get; set; }
        public DateTime? PForm19Date { get; set; }
        public byte? PClass { get; set; }
        public decimal? PTdsRate { get; set; }
        public decimal? PCommRateBag { get; set; }
        public string? PTInNo { get; set; }
        public string? PPhoneNo { get; set; }
        public string? PMobNo { get; set; }
        public decimal? PCreditAmountLimit { get; set; }
        public byte? PCreditDaysLimit { get; set; }
        public string? PPanNumber { get; set; }
        public decimal? POldAccode { get; set; }
        public string? PDltHead { get; set; }
        public short? PCcCODE { get; set; }
        public bool? PStaxApply { get; set; }
        public short? PDistance { get; set; }
        public byte? PDefaultSaleType { get; set; }
        public byte? PDefaultTaxType { get; set; }
        public decimal? PDefaultFrieghtRate { get; set; }
        public string? PVatno { get; set; }
        //public string? PCstno { get; set; }
        public short? PStateCode { get; set; }
        public decimal? PBrate { get; set; }
        public int? PSapPoNo { get; set; }
        public DateTime? PSapPoDate { get; set; }
        public string? PGstin { get; set; }
        //public int? PStatecode { get; set; }
        public bool? PForceTcs { get; set; }
        public bool? PTcsNotApplicable { get; set; }
        public string? PTcsAc { get; set; }
        public byte? PVerificationStatus { get; set; }
        public string? PVerifiedLegalName { get; set; }
        public string? PVerifiedTradeName { get; set; }
        public string? PVerifiedAddress1 { get; set; }
        public string? PVerifiedAddress2 { get; set; }
        public string? PVerifiedAddress3 { get; set; }
        public string? PVerifiedAddress4 { get; set; }
        public string? PVerifiedLocation { get; set; }
        public string? PVerifiedStateCode { get; set; }
        public string? PVerifiedPinCode { get; set; }
        public string? PVerifiedTaxType { get; set; }
        public string? PVerifiedStatus { get; set; }
        public bool? PTurnOver10Cr { get; set; }
        public bool? PDoubleTdsRate { get; set; }
        public bool? PDeclarationReceived { get; set; }
        public string? PIecCode { get; set; }
        public string? PArnNo { get; set; }
        public string? PEmailId { get; set; }
        public string? PPartyType { get; set; }
        public string? PAuthPersonName { get; set; }
        public string? PAuthPersonDesig { get; set; }
}
#endregion

#region Sales_UpdatePartyDto
public class Sales_UpdatePartyDto
{
        public string? PName { get; set; }
        public string? PPrAdd { get; set; }
        public string? PScAdd { get; set; }
        public string? PAcCode { get; set; }
        public string? PCity { get; set; }
        public string? PState { get; set; }
        public string PType { get; set; } = string.Empty;
        public decimal? PCommRate { get; set; }
        public bool? PLock { get; set; }
        public string? PEccNo { get; set; }
        public bool? PInternal { get; set; }
        public bool? PRateType { get; set; }
        public bool? PCreditSale { get; set; }
        public string? PUpttNo { get; set; }
        public DateTime? PUpttDate { get; set; }
        public string? PCstNo { get; set; }
        public DateTime? PCstDate { get; set; }
        public string? PForm19No { get; set; }
        public DateTime? PForm19Date { get; set; }
        public byte? PClass { get; set; }
        public decimal? PTdsRate { get; set; }
        public decimal? PCommRateBag { get; set; }
        public string? PTInNo { get; set; }
        public string? PPhoneNo { get; set; }
        public string? PMobNo { get; set; }
        public decimal? PCreditAmountLimit { get; set; }
        public byte? PCreditDaysLimit { get; set; }
        public string? PPanNumber { get; set; }
        public decimal? POldAccode { get; set; }
        public string? PDltHead { get; set; }
        public short? PCcCODE { get; set; }
        public bool? PStaxApply { get; set; }
        public short? PDistance { get; set; }
        public byte? PDefaultSaleType { get; set; }
        public byte? PDefaultTaxType { get; set; }
        public decimal? PDefaultFrieghtRate { get; set; }
        public string? PVatno { get; set; }
        //public string? PCstno { get; set; }
        public short? PStateCode { get; set; }
        public decimal? PBrate { get; set; }
        public int? PSapPoNo { get; set; }
        public DateTime? PSapPoDate { get; set; }
        public string? PGstin { get; set; }
        //public int? PStatecode { get; set; }
        public bool? PForceTcs { get; set; }
        public bool? PTcsNotApplicable { get; set; }
        public string? PTcsAc { get; set; }
        public byte? PVerificationStatus { get; set; }
        public string? PVerifiedLegalName { get; set; }
        public string? PVerifiedTradeName { get; set; }
        public string? PVerifiedAddress1 { get; set; }
        public string? PVerifiedAddress2 { get; set; }
        public string? PVerifiedAddress3 { get; set; }
        public string? PVerifiedAddress4 { get; set; }
        public string? PVerifiedLocation { get; set; }
        public string? PVerifiedStateCode { get; set; }
        public string? PVerifiedPinCode { get; set; }
        public string? PVerifiedTaxType { get; set; }
        public string? PVerifiedStatus { get; set; }
        public bool? PTurnOver10Cr { get; set; }
        public bool? PDoubleTdsRate { get; set; }
        public bool? PDeclarationReceived { get; set; }
        public string? PIecCode { get; set; }
        public string? PArnNo { get; set; }
        public string? PEmailId { get; set; }
        public string? PPartyType { get; set; }
        public string? PAuthPersonName { get; set; }
        public string? PAuthPersonDesig { get; set; }
}
#endregion        