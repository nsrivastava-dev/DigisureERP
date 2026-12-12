using System.ComponentModel.DataAnnotations;
using DigisureERP.Application.Common.Export;

namespace DigisureERP.Application.DTOs.Finance.Activities;

#region FixedAssetDto
public class FixedAssetDto
{
    public int FaCode { get; set; }
    public string FaName { get; set; } = string.Empty;
    public decimal? FaOrgQty { get; set; }
    public string? FaUom { get; set; }
    public decimal? FaOrgCost { get; set; }
    public string? FaAcCode { get; set; }
    public string? FaProvDepreAc { get; set; }
    public string? FaDepreAc { get; set; }
    public DateTime? FaInstallDate { get; set; }
    public DateTime? FaDepriDate { get; set; }
    public decimal? FaDepriRate { get; set; }
    public byte FaDepriType { get; set; }
    public decimal? FaDepriAmount { get; set; }
    public decimal? FaDepriRateIt { get; set; }
    public byte? FaDepriTypeIt { get; set; }
    public decimal? FaDepriAmountIt { get; set; }
    public byte? FaBlock { get; set; }
    public string? FaLocation { get; set; }
    public string? FaFolioNo { get; set; }
    public string? FaManufacturer { get; set; }
    public string? FaSupplier { get; set; }
    public string? FaMachineNo { get; set; }
    public string? FaMake { get; set; }
    public string? FaFloorSpace { get; set; }
    public string? FaMaintBy { get; set; }
    public string? FaRegNo { get; set; }
    public string? FaEngNo { get; set; }
    public string? FaChasisNo { get; set; }
    public decimal? FaPurchasePrice { get; set; }
    public decimal? FaDuty { get; set; }
    public decimal? FaTransport { get; set; }
    public decimal? FaLoading { get; set; }
    public decimal? FaInstallCharges { get; set; }
    public decimal? FaStoreCharges { get; set; }
    public decimal? FaLabourCharges { get; set; }
    public decimal? FaOtherCharges { get; set; }
    public decimal? FaMiscCharges { get; set; }
    public DateTime? FaStartDate { get; set; }
    public DateTime? FaEndDate { get; set; }
    public bool? FaInsuranceSpare { get; set; }
    public int? FaParentAsset { get; set; }
    public string? FaNarration { get; set; }
    public byte? FaLocationCode { get; set; }
    public int? FaMfgYear { get; set; }
    public byte? FaEquipmentType { get; set; }
    public string? FaInsurancePolicyNo { get; set; }
    public DateTime? FaInsuranceDate { get; set; }
    public string? FaInsurerPerson { get; set; }
    public decimal? FaFirstYearDepretiationRate { get; set; }
}
#endregion

#region CreateFixedAssetDto
public class CreateFixedAssetDto
{
    public int FaCode { get; set; }
    public string FaName { get; set; } = string.Empty;
    public decimal? FaOrgQty { get; set; }
    public string? FaUom { get; set; }
    public decimal? FaOrgCost { get; set; }
    public string? FaAcCode { get; set; }
    public string? FaProvDepreAc { get; set; }
    public string? FaDepreAc { get; set; }
    public DateTime? FaInstallDate { get; set; }
    public DateTime? FaDepriDate { get; set; }
    public decimal? FaDepriRate { get; set; }
    public byte FaDepriType { get; set; }
    public decimal? FaDepriAmount { get; set; }
    public decimal? FaDepriRateIt { get; set; }
    public byte? FaDepriTypeIt { get; set; }
    public decimal? FaDepriAmountIt { get; set; }
    public byte? FaBlock { get; set; }
    public string? FaLocation { get; set; }
    public string? FaFolioNo { get; set; }
    public string? FaManufacturer { get; set; }
    public string? FaSupplier { get; set; }
    public string? FaMachineNo { get; set; }
    public string? FaMake { get; set; }
    public string? FaFloorSpace { get; set; }
    public string? FaMaintBy { get; set; }
    public string? FaRegNo { get; set; }
    public string? FaEngNo { get; set; }
    public string? FaChasisNo { get; set; }
    public decimal? FaPurchasePrice { get; set; }
    public decimal? FaDuty { get; set; }
    public decimal? FaTransport { get; set; }
    public decimal? FaLoading { get; set; }
    public decimal? FaInstallCharges { get; set; }
    public decimal? FaStoreCharges { get; set; }
    public decimal? FaLabourCharges { get; set; }
    public decimal? FaOtherCharges { get; set; }
    public decimal? FaMiscCharges { get; set; }
    public DateTime? FaStartDate { get; set; }
    public DateTime? FaEndDate { get; set; }
    public bool? FaInsuranceSpare { get; set; }
    public int? FaParentAsset { get; set; }
    public string? FaNarration { get; set; }
    public byte? FaLocationCode { get; set; }
    public int? FaMfgYear { get; set; }
    public byte? FaEquipmentType { get; set; }
    public string? FaInsurancePolicyNo { get; set; }
    public DateTime? FaInsuranceDate { get; set; }
    public string? FaInsurerPerson { get; set; }
    public decimal? FaFirstYearDepretiationRate { get; set; }
}
#endregion

#region UpdateFixedAssetDto
public class UpdateFixedAssetDto
{
    public string FaName { get; set; } = string.Empty;
    public decimal? FaOrgQty { get; set; }
    public string? FaUom { get; set; }
    public decimal? FaOrgCost { get; set; }
    public string? FaAcCode { get; set; }
    public string? FaProvDepreAc { get; set; }
    public string? FaDepreAc { get; set; }
    public DateTime? FaInstallDate { get; set; }
    public DateTime? FaDepriDate { get; set; }
    public decimal? FaDepriRate { get; set; }
    public byte FaDepriType { get; set; }
    public decimal? FaDepriAmount { get; set; }
    public decimal? FaDepriRateIt { get; set; }
    public byte? FaDepriTypeIt { get; set; }
    public decimal? FaDepriAmountIt { get; set; }
    public byte? FaBlock { get; set; }
    public string? FaLocation { get; set; }
    public string? FaFolioNo { get; set; }
    public string? FaManufacturer { get; set; }
    public string? FaSupplier { get; set; }
    public string? FaMachineNo { get; set; }
    public string? FaMake { get; set; }
    public string? FaFloorSpace { get; set; }
    public string? FaMaintBy { get; set; }
    public string? FaRegNo { get; set; }
    public string? FaEngNo { get; set; }
    public string? FaChasisNo { get; set; }
    public decimal? FaPurchasePrice { get; set; }
    public decimal? FaDuty { get; set; }
    public decimal? FaTransport { get; set; }
    public decimal? FaLoading { get; set; }
    public decimal? FaInstallCharges { get; set; }
    public decimal? FaStoreCharges { get; set; }
    public decimal? FaLabourCharges { get; set; }
    public decimal? FaOtherCharges { get; set; }
    public decimal? FaMiscCharges { get; set; }
    public DateTime? FaStartDate { get; set; }
    public DateTime? FaEndDate { get; set; }
    public bool? FaInsuranceSpare { get; set; }
    public int? FaParentAsset { get; set; }
    public string? FaNarration { get; set; }
    public byte? FaLocationCode { get; set; }
    public int? FaMfgYear { get; set; }
    public byte? FaEquipmentType { get; set; }
    public string? FaInsurancePolicyNo { get; set; }
    public DateTime? FaInsuranceDate { get; set; }
    public string? FaInsurerPerson { get; set; }
    public decimal? FaFirstYearDepretiationRate { get; set; }
}
#endregion

#region FixedAssetExportRow
public class FixedAssetExportRow
{
    [Display(Name = "Code")]
    [ExportColumn(1)]
    public int FaCode { get; set; }

    [Display(Name = "Name")]
    [ExportColumn(2)]
    public string FaName { get; set; } = string.Empty;

    [Display(Name = "Block")]
    [ExportColumn(3)]
    public byte? FaBlock { get; set; }

    [Display(Name = "Account")]
    [ExportColumn(4)]
    public string? FaAcCode { get; set; }

    [Display(Name = "Original Cost")]
    [ExportColumn(5)]
    public decimal? FaOrgCost { get; set; }

    [Display(Name = "Install Date")]
    [ExportColumn(6)]
    public DateTime? FaInstallDate { get; set; }

    [Display(Name = "Location")]
    [ExportColumn(7)]
    public string? FaLocation { get; set; }
}
#endregion

#region FixedAssetLookupDto
public class FixedAssetLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion
