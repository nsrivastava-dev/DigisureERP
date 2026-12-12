using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Services.Finance.Activities;

// == Fixed Assets (Finance / Activities)
public class FixedAssetService
{
    private readonly IFixedAssetRepository _repo;
    public FixedAssetService(IFixedAssetRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<FixedAssetDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetLookupAsync
    public async Task<List<FixedAssetLookupDto>> GetLookupAsync()
        => (await _repo.GetAllAsync())
            .OrderBy(x => x.FaName)
            .Select(x => new FixedAssetLookupDto { id = x.FaCode.ToString(), name = x.FaName })
            .ToList();
    #endregion

    #region GetExportDataAsync
    public async Task<List<FixedAssetExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new FixedAssetExportRow
        {
            FaCode      = x.FaCode,
            FaName      = x.FaName,
            FaBlock     = x.FaBlock,
            FaAcCode    = x.FaAcCode,
            FaOrgCost   = x.FaOrgCost,
            FaInstallDate = x.FaInstallDate,
            FaLocation  = x.FaLocation,
        }).ToList();
    }
    #endregion

    #region GetByIdAsync
    public async Task<FixedAssetDto?> GetByIdAsync(int faCode)
    {
        var row = await _repo.GetByIdAsync(faCode);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateFixedAssetDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = MapToEntity(dto);
            var result = await _repo.AddAsync(entity);
            if (result != null)
            {
                res.Code = result.Code;
                res.Success = result.Success;
                res.Message = result.Message;
            }
        }
        catch (Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }
    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(int faCode, UpdateFixedAssetDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(faCode)
                ?? throw new InvalidOperationException("Fixed Asset not found.");

            entity.FaName                      = dto.FaName;
            entity.FaOrgQty                    = dto.FaOrgQty;
            entity.FaUom                       = dto.FaUom;
            entity.FaOrgCost                   = dto.FaOrgCost;
            entity.FaAcCode                    = dto.FaAcCode;
            entity.FaProvDepreAc               = dto.FaProvDepreAc;
            entity.FaDepreAc                   = dto.FaDepreAc;
            entity.FaInstallDate               = dto.FaInstallDate;
            entity.FaDepriDate                 = dto.FaDepriDate;
            entity.FaDepriRate                 = dto.FaDepriRate;
            entity.FaDepriType                 = dto.FaDepriType;
            entity.FaDepriAmount               = dto.FaDepriAmount;
            entity.FaDepriRateIt               = dto.FaDepriRateIt;
            entity.FaDepriTypeIt               = dto.FaDepriTypeIt;
            entity.FaDepriAmountIt             = dto.FaDepriAmountIt;
            entity.FaBlock                     = dto.FaBlock;
            entity.FaLocation                  = dto.FaLocation;
            entity.FaFolioNo                   = dto.FaFolioNo;
            entity.FaManufacturer              = dto.FaManufacturer;
            entity.FaSupplier                  = dto.FaSupplier;
            entity.FaMachineNo                 = dto.FaMachineNo;
            entity.FaMake                      = dto.FaMake;
            entity.FaFloorSpace                = dto.FaFloorSpace;
            entity.FaMaintBy                   = dto.FaMaintBy;
            entity.FaRegNo                     = dto.FaRegNo;
            entity.FaEngNo                     = dto.FaEngNo;
            entity.FaChasisNo                  = dto.FaChasisNo;
            entity.FaPurchasePrice             = dto.FaPurchasePrice;
            entity.FaDuty                      = dto.FaDuty;
            entity.FaTransport                 = dto.FaTransport;
            entity.FaLoading                   = dto.FaLoading;
            entity.FaInstallCharges            = dto.FaInstallCharges;
            entity.FaStoreCharges              = dto.FaStoreCharges;
            entity.FaLabourCharges             = dto.FaLabourCharges;
            entity.FaOtherCharges              = dto.FaOtherCharges;
            entity.FaMiscCharges               = dto.FaMiscCharges;
            entity.FaStartDate                 = dto.FaStartDate;
            entity.FaEndDate                   = dto.FaEndDate;
            entity.FaInsuranceSpare            = dto.FaInsuranceSpare;
            entity.FaParentAsset               = dto.FaParentAsset;
            entity.FaNarration                 = dto.FaNarration;
            entity.FaLocationCode              = dto.FaLocationCode;
            entity.FaMfgYear                   = dto.FaMfgYear;
            entity.FaEquipmentType             = dto.FaEquipmentType;
            entity.FaInsurancePolicyNo         = dto.FaInsurancePolicyNo;
            entity.FaInsuranceDate             = dto.FaInsuranceDate;
            entity.FaInsurerPerson             = dto.FaInsurerPerson;
            entity.FaFirstYearDepretiationRate = dto.FaFirstYearDepretiationRate;

            var resData = await _repo.UpdateAsync(entity);
            if (resData != null)
            {
                res.Code = resData.Code;
                res.Success = resData.Success;
                res.Message = resData.Message;
            }
        }
        catch (Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }
    #endregion

    #region DeleteAsync
    public async Task<CommonResponse> DeleteAsync(int faCode)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(faCode);
            if (resData != null)
            {
                res.Code = resData.Code;
                res.Success = resData.Success;
                res.Message = resData.Message;
            }
        }
        catch (Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }
    #endregion

    #region MapToDto
    private static FixedAssetDto MapToDto(FixedAsset e) => new()
    {
        FaCode                      = e.FaCode,
        FaName                      = e.FaName,
        FaOrgQty                    = e.FaOrgQty,
        FaUom                       = e.FaUom,
        FaOrgCost                   = e.FaOrgCost,
        FaAcCode                    = e.FaAcCode,
        FaProvDepreAc               = e.FaProvDepreAc,
        FaDepreAc                   = e.FaDepreAc,
        FaInstallDate               = e.FaInstallDate,
        FaDepriDate                 = e.FaDepriDate,
        FaDepriRate                 = e.FaDepriRate,
        FaDepriType                 = e.FaDepriType,
        FaDepriAmount               = e.FaDepriAmount,
        FaDepriRateIt               = e.FaDepriRateIt,
        FaDepriTypeIt               = e.FaDepriTypeIt,
        FaDepriAmountIt             = e.FaDepriAmountIt,
        FaBlock                     = e.FaBlock,
        FaLocation                  = e.FaLocation,
        FaFolioNo                   = e.FaFolioNo,
        FaManufacturer              = e.FaManufacturer,
        FaSupplier                  = e.FaSupplier,
        FaMachineNo                 = e.FaMachineNo,
        FaMake                      = e.FaMake,
        FaFloorSpace                = e.FaFloorSpace,
        FaMaintBy                   = e.FaMaintBy,
        FaRegNo                     = e.FaRegNo,
        FaEngNo                     = e.FaEngNo,
        FaChasisNo                  = e.FaChasisNo,
        FaPurchasePrice             = e.FaPurchasePrice,
        FaDuty                      = e.FaDuty,
        FaTransport                 = e.FaTransport,
        FaLoading                   = e.FaLoading,
        FaInstallCharges            = e.FaInstallCharges,
        FaStoreCharges              = e.FaStoreCharges,
        FaLabourCharges             = e.FaLabourCharges,
        FaOtherCharges              = e.FaOtherCharges,
        FaMiscCharges               = e.FaMiscCharges,
        FaStartDate                 = e.FaStartDate,
        FaEndDate                   = e.FaEndDate,
        FaInsuranceSpare            = e.FaInsuranceSpare,
        FaParentAsset               = e.FaParentAsset,
        FaNarration                 = e.FaNarration,
        FaLocationCode              = e.FaLocationCode,
        FaMfgYear                   = e.FaMfgYear,
        FaEquipmentType             = e.FaEquipmentType,
        FaInsurancePolicyNo         = e.FaInsurancePolicyNo,
        FaInsuranceDate             = e.FaInsuranceDate,
        FaInsurerPerson             = e.FaInsurerPerson,
        FaFirstYearDepretiationRate = e.FaFirstYearDepretiationRate,
    };
    #endregion

    #region MapToEntity
    private static FixedAsset MapToEntity(CreateFixedAssetDto dto) => new()
    {
        FaCode                      = dto.FaCode,
        FaName                      = dto.FaName,
        FaOrgQty                    = dto.FaOrgQty,
        FaUom                       = dto.FaUom,
        FaOrgCost                   = dto.FaOrgCost,
        FaAcCode                    = dto.FaAcCode,
        FaProvDepreAc               = dto.FaProvDepreAc,
        FaDepreAc                   = dto.FaDepreAc,
        FaInstallDate               = dto.FaInstallDate,
        FaDepriDate                 = dto.FaDepriDate,
        FaDepriRate                 = dto.FaDepriRate,
        FaDepriType                 = dto.FaDepriType,
        FaDepriAmount               = dto.FaDepriAmount,
        FaDepriRateIt               = dto.FaDepriRateIt,
        FaDepriTypeIt               = dto.FaDepriTypeIt,
        FaDepriAmountIt             = dto.FaDepriAmountIt,
        FaBlock                     = dto.FaBlock,
        FaLocation                  = dto.FaLocation,
        FaFolioNo                   = dto.FaFolioNo,
        FaManufacturer              = dto.FaManufacturer,
        FaSupplier                  = dto.FaSupplier,
        FaMachineNo                 = dto.FaMachineNo,
        FaMake                      = dto.FaMake,
        FaFloorSpace                = dto.FaFloorSpace,
        FaMaintBy                   = dto.FaMaintBy,
        FaRegNo                     = dto.FaRegNo,
        FaEngNo                     = dto.FaEngNo,
        FaChasisNo                  = dto.FaChasisNo,
        FaPurchasePrice             = dto.FaPurchasePrice,
        FaDuty                      = dto.FaDuty,
        FaTransport                 = dto.FaTransport,
        FaLoading                   = dto.FaLoading,
        FaInstallCharges            = dto.FaInstallCharges,
        FaStoreCharges              = dto.FaStoreCharges,
        FaLabourCharges             = dto.FaLabourCharges,
        FaOtherCharges              = dto.FaOtherCharges,
        FaMiscCharges               = dto.FaMiscCharges,
        FaStartDate                 = dto.FaStartDate,
        FaEndDate                   = dto.FaEndDate,
        FaInsuranceSpare            = dto.FaInsuranceSpare,
        FaParentAsset               = dto.FaParentAsset,
        FaNarration                 = dto.FaNarration,
        FaLocationCode              = dto.FaLocationCode,
        FaMfgYear                   = dto.FaMfgYear,
        FaEquipmentType             = dto.FaEquipmentType,
        FaInsurancePolicyNo         = dto.FaInsurancePolicyNo,
        FaInsuranceDate             = dto.FaInsuranceDate,
        FaInsurerPerson             = dto.FaInsurerPerson,
        FaFirstYearDepretiationRate = dto.FaFirstYearDepretiationRate,
    };
    #endregion
}
