using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Services.Material.Master;        
public class Material_SupplierService
{
    #region Initialization
    private readonly IMaterialSupplierRepository _repo;
    public Material_SupplierService(IMaterialSupplierRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<Material_SupplierExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new Material_SupplierExportRow
        {
            SpCode = x.SpCode,
            SpName = x.SpName,
            SpPrAdd = x.SpPrAdd,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<Material_SupplierLookupDto>> GetLookupAsync()
    {
        var _Supplier = await _repo.GetAllAsync();

        return _Supplier
            .OrderBy(x => x.SpCode)
            .Select(x => new Material_SupplierLookupDto
            {
                id = x.SpCode,
                name = x.SpName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Material_SupplierDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Material_SupplierDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Material_CreateSupplierDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new Material_Supplier
            {
                SpCode = dto.SpCode,
                SpName = dto.SpName,
                SpPrAdd = dto.SpPrAdd,
                SpScAdd = dto.SpScAdd,
                SpCity = dto.SpCity,
                SpState = dto.SpState,
                SpPin = dto.SpPin,
                SpPhone1 = dto.SpPhone1,
                SpPhone2 = dto.SpPhone2,
                SpPhone3 = dto.SpPhone3,
                SpFax = dto.SpFax,
                SpEmail = dto.SpEmail,
                SpAcode = dto.SpAcode,
                SpUpttno = dto.SpUpttno,
                SpCstno = dto.SpCstno,
                SpEccno = dto.SpEccno,
                SpRange = dto.SpRange,
                SpContPer = dto.SpContPer,
                SpType = dto.SpType,
                SpNarr = dto.SpNarr,
                SpCrPeriod = dto.SpCrPeriod,
                SpCategory = dto.SpCategory,
                SpClass = dto.SpClass,
                SpLock = dto.SpLock,
                SpOldCode = dto.SpOldCode,
                SpRegion = dto.SpRegion,
                NewCode = dto.NewCode,
                SpTinNo = dto.SpTinNo,
                SpInternal = dto.SpInternal,
                SpServiceTAXNo = dto.SpServiceTAXNo,
                SpDetailCode = dto.SpDetailCode,
                SpCcCode = dto.SpCcCode,
                SpStateCode = dto.SpStateCode,
                SpRetainAcCode = dto.SpRetainAcCode,
                SpContactPerson = dto.SpContactPerson,
                SpContactPersonPh = dto.SpContactPersonPh,
                SpRevChgApplicable = dto.SpRevChgApplicable,
                SpGstin = dto.SpGstin,
                SpComposition = dto.SpComposition,
                SpDeclarationReceived = dto.SpDeclarationReceived,
                SpDoubleTdsRate = dto.SpDoubleTdsRate,
                SpTurnOver10Cr = dto.SpTurnOver10Cr,
                SpInvitationEmailStatus = dto.SpInvitationEmailStatus,
                SpVendorApprovalStatus = dto.SpVendorApprovalStatus,
                SpPanno = dto.SpPanno,
                SpCinNo = dto.SpCinNo,
                SpAadharNo = dto.SpAadharNo,
                SpBankName = dto.SpBankName,
                SpBankAcNo = dto.SpBankAcNo,
                SpIfscCode = dto.SpIfscCode,
                SpMsme = dto.SpMsme,
            };
            var result =  await _repo.AddAsync(entity);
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
    public async Task<CommonResponse> UpdateAsync(string id, Material_UpdateSupplierDto dto)
    {
        var res = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("Supplier not found.");                    
            }
                    entity.SpName = dto.SpName;
                    entity.SpPrAdd = dto.SpPrAdd;
                    entity.SpScAdd = dto.SpScAdd;
                    entity.SpCity = dto.SpCity;
                    entity.SpState = dto.SpState;
                    entity.SpPin = dto.SpPin;
                    entity.SpPhone1 = dto.SpPhone1;
                    entity.SpPhone2 = dto.SpPhone2;
                    entity.SpPhone3 = dto.SpPhone3;
                    entity.SpFax = dto.SpFax;
                    entity.SpEmail = dto.SpEmail;
                    entity.SpAcode = dto.SpAcode;
                    entity.SpUpttno = dto.SpUpttno;
                    entity.SpCstno = dto.SpCstno;
                    entity.SpEccno = dto.SpEccno;
                    entity.SpRange = dto.SpRange;
                    entity.SpContPer = dto.SpContPer;
                    entity.SpType = dto.SpType;
                    entity.SpNarr = dto.SpNarr;
                    entity.SpCrPeriod = dto.SpCrPeriod;
                    entity.SpCategory = dto.SpCategory;
                    entity.SpClass = dto.SpClass;
                    entity.SpLock = dto.SpLock;
                    entity.SpOldCode = dto.SpOldCode;
                    entity.SpRegion = dto.SpRegion;
                    entity.NewCode = dto.NewCode;
                    entity.SpTinNo = dto.SpTinNo;
                    entity.SpInternal = dto.SpInternal;
                    entity.SpServiceTAXNo = dto.SpServiceTAXNo;
                    entity.SpDetailCode = dto.SpDetailCode;
                    entity.SpCcCode = dto.SpCcCode;
                    entity.SpStateCode = dto.SpStateCode;
                    entity.SpRetainAcCode = dto.SpRetainAcCode;
                    entity.SpContactPerson = dto.SpContactPerson;
                    entity.SpContactPersonPh = dto.SpContactPersonPh;
                    entity.SpRevChgApplicable = dto.SpRevChgApplicable;
                    entity.SpGstin = dto.SpGstin;
                    entity.SpComposition = dto.SpComposition;
                    entity.SpDeclarationReceived = dto.SpDeclarationReceived;
                    entity.SpDoubleTdsRate = dto.SpDoubleTdsRate;
                    entity.SpTurnOver10Cr = dto.SpTurnOver10Cr;
                    entity.SpInvitationEmailStatus = dto.SpInvitationEmailStatus;
                    entity.SpVendorApprovalStatus = dto.SpVendorApprovalStatus;
                    entity.SpPanno = dto.SpPanno;
                    entity.SpCinNo = dto.SpCinNo;
                    entity.SpAadharNo = dto.SpAadharNo;
                    entity.SpBankName = dto.SpBankName;
                    entity.SpBankAcNo = dto.SpBankAcNo;
                    entity.SpIfscCode = dto.SpIfscCode;
                    entity.SpMsme = dto.SpMsme;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id)
    {
        try
        {
            var resData = await _repo.DeleteAsync(id);
            if (resData != null && resData.Any())
            {
                return resData;
            }

            return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Code = "999",
                Success = false,
                Message = "No response received from repository.",
                CanDelete = false
            }
        };
        }
        catch (Exception ex)
        {
            return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Code = "999",
                Success = false,
                Message = ex.Message,
                CanDelete = false
            }
        };
        }
    }

    #endregion

    #region MapToDto
    private static Material_SupplierDto MapToDto(Material_Supplier e) => new()
    {
                SpCode = e.SpCode,
                SpName = e.SpName,
                SpPrAdd = e.SpPrAdd,
                SpScAdd = e.SpScAdd,
                SpCity = e.SpCity,
                SpState = e.SpState,
                SpPin = e.SpPin,
                SpPhone1 = e.SpPhone1,
                SpPhone2 = e.SpPhone2,
                SpPhone3 = e.SpPhone3,
                SpFax = e.SpFax,
                SpEmail = e.SpEmail,
                SpAcode = e.SpAcode,
                SpUpttno = e.SpUpttno,
                SpCstno = e.SpCstno,
                SpEccno = e.SpEccno,
                SpRange = e.SpRange,
                SpContPer = e.SpContPer,
                SpType = e.SpType,
                SpNarr = e.SpNarr,
                SpCrPeriod = e.SpCrPeriod,
                SpCategory = e.SpCategory,
                SpClass = e.SpClass,
                SpLock = e.SpLock,
                SpOldCode = e.SpOldCode,
                SpRegion = e.SpRegion,
                NewCode = e.NewCode,
                SpTinNo = e.SpTinNo,
                SpInternal = e.SpInternal,
                SpServiceTAXNo = e.SpServiceTAXNo,
                SpDetailCode = e.SpDetailCode,
                SpCcCode = e.SpCcCode,
                SpStateCode = e.SpStateCode,
                SpRetainAcCode = e.SpRetainAcCode,
                SpContactPerson = e.SpContactPerson,
                SpContactPersonPh = e.SpContactPersonPh,
                SpRevChgApplicable = e.SpRevChgApplicable,
                SpGstin = e.SpGstin,
                SpComposition = e.SpComposition,
                SpDeclarationReceived = e.SpDeclarationReceived,
                SpDoubleTdsRate = e.SpDoubleTdsRate,
                SpTurnOver10Cr = e.SpTurnOver10Cr,
                SpInvitationEmailStatus = e.SpInvitationEmailStatus,
                SpVendorApprovalStatus = e.SpVendorApprovalStatus,
                SpPanno = e.SpPanno,
                SpCinNo = e.SpCinNo,
                SpAadharNo = e.SpAadharNo,
                SpBankName = e.SpBankName,
                SpBankAcNo = e.SpBankAcNo,
                SpIfscCode = e.SpIfscCode,
                SpMsme = e.SpMsme,
    };
    #endregion
}