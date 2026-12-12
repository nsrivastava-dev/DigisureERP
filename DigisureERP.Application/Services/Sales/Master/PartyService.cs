using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Application.Interfaces.Sales.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Services.Sales.Master;        
public class PartyService
{
    #region Initialization
    private readonly IPartyRepository _repo;
    public PartyService(IPartyRepository repo) => _repo = repo;
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Sales_PartyDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Sales_PartyDto?> GetByIdAsync(int id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Sales_CreatePartyDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Party
            {
                PCode = dto.PCode,
                PName = dto.PName,
                PPrAdd = dto.PPrAdd,
                PScAdd = dto.PScAdd,
                PAcCode = dto.PAcCode,
                PCity = dto.PCity,
                PState = dto.PState,
                PType = dto.PType,
                PCommRate = dto.PCommRate,
                PLock = dto.PLock,
                PEccNo = dto.PEccNo,
                PInternal = dto.PInternal,
                PRateType = dto.PRateType,
                PCreditSale = dto.PCreditSale,
                PUpttNo = dto.PUpttNo,
                PUpttDate = dto.PUpttDate,
                PCstNo = dto.PCstNo,
                PCstDate = dto.PCstDate,
                PForm19No = dto.PForm19No,
                PForm19Date = dto.PForm19Date,
                PClass = dto.PClass,
                PTdsRate = dto.PTdsRate,
                PCommRateBag = dto.PCommRateBag,
                PTInNo = dto.PTInNo,
                PPhoneNo = dto.PPhoneNo,
                PMobNo = dto.PMobNo,
                PCreditAmountLimit = dto.PCreditAmountLimit,
                PCreditDaysLimit = dto.PCreditDaysLimit,
                PPanNumber = dto.PPanNumber,
                POldAccode = dto.POldAccode,
                PDltHead = dto.PDltHead,
                PCcCODE = dto.PCcCODE,
                PStaxApply = dto.PStaxApply,
                PDistance = dto.PDistance,
                PDefaultSaleType = dto.PDefaultSaleType,
                PDefaultTaxType = dto.PDefaultTaxType,
                PDefaultFrieghtRate = dto.PDefaultFrieghtRate,
                PVatno = dto.PVatno,
                //PCstno = dto.PCstno,
                PStateCode = dto.PStateCode,
                PBrate = dto.PBrate,
                PSapPoNo = dto.PSapPoNo,
                PSapPoDate = dto.PSapPoDate,
                PGstin = dto.PGstin,
                //PStatecode = dto.PStatecode,
                PForceTcs = dto.PForceTcs,
                PTcsNotApplicable = dto.PTcsNotApplicable,
                PTcsAc = dto.PTcsAc,
                PVerificationStatus = dto.PVerificationStatus,
                PVerifiedLegalName = dto.PVerifiedLegalName,
                PVerifiedTradeName = dto.PVerifiedTradeName,
                PVerifiedAddress1 = dto.PVerifiedAddress1,
                PVerifiedAddress2 = dto.PVerifiedAddress2,
                PVerifiedAddress3 = dto.PVerifiedAddress3,
                PVerifiedAddress4 = dto.PVerifiedAddress4,
                PVerifiedLocation = dto.PVerifiedLocation,
                PVerifiedStateCode = dto.PVerifiedStateCode,
                PVerifiedPinCode = dto.PVerifiedPinCode,
                PVerifiedTaxType = dto.PVerifiedTaxType,
                PVerifiedStatus = dto.PVerifiedStatus,
                PTurnOver10Cr = dto.PTurnOver10Cr,
                PDoubleTdsRate = dto.PDoubleTdsRate,
                PDeclarationReceived = dto.PDeclarationReceived,
                PIecCode = dto.PIecCode,
                PArnNo = dto.PArnNo,
                PEmailId = dto.PEmailId,
                PPartyType = dto.PPartyType,
                PAuthPersonName = dto.PAuthPersonName,
                PAuthPersonDesig = dto.PAuthPersonDesig,
            };

            var resData = await _repo.AddAsync(entity);
            if (resData != null)
            {
                response = resData;
            }
        }
        catch (Exception ex)
        {
            response.Code = "999";
            response.Success = false;
            response.Message = ex.Message;

        }
        return response;
    }

    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(int id, Sales_UpdatePartyDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("Party not found.");                    
            }
                    entity.PName = dto.PName;
                    entity.PPrAdd = dto.PPrAdd;
                    entity.PScAdd = dto.PScAdd;
                    entity.PAcCode = dto.PAcCode;
                    entity.PCity = dto.PCity;
                    entity.PState = dto.PState;
                    entity.PType = dto.PType;
                    entity.PCommRate = dto.PCommRate;
                    entity.PLock = dto.PLock;
                    entity.PEccNo = dto.PEccNo;
                    entity.PInternal = dto.PInternal;
                    entity.PRateType = dto.PRateType;
                    entity.PCreditSale = dto.PCreditSale;
                    entity.PUpttNo = dto.PUpttNo;
                    entity.PUpttDate = dto.PUpttDate;
                    entity.PCstNo = dto.PCstNo;
                    entity.PCstDate = dto.PCstDate;
                    entity.PForm19No = dto.PForm19No;
                    entity.PForm19Date = dto.PForm19Date;
                    entity.PClass = dto.PClass;
                    entity.PTdsRate = dto.PTdsRate;
                    entity.PCommRateBag = dto.PCommRateBag;
                    entity.PTInNo = dto.PTInNo;
                    entity.PPhoneNo = dto.PPhoneNo;
                    entity.PMobNo = dto.PMobNo;
                    entity.PCreditAmountLimit = dto.PCreditAmountLimit;
                    entity.PCreditDaysLimit = dto.PCreditDaysLimit;
                    entity.PPanNumber = dto.PPanNumber;
                    entity.POldAccode = dto.POldAccode;
                    entity.PDltHead = dto.PDltHead;
                    entity.PCcCODE = dto.PCcCODE;
                    entity.PStaxApply = dto.PStaxApply;
                    entity.PDistance = dto.PDistance;
                    entity.PDefaultSaleType = dto.PDefaultSaleType;
                    entity.PDefaultTaxType = dto.PDefaultTaxType;
                    entity.PDefaultFrieghtRate = dto.PDefaultFrieghtRate;
                    entity.PVatno = dto.PVatno;
                    //entity.PCstno = dto.PCstno;
                    entity.PStateCode = dto.PStateCode;
                    entity.PBrate = dto.PBrate;
                    entity.PSapPoNo = dto.PSapPoNo;
                    entity.PSapPoDate = dto.PSapPoDate;
                    entity.PGstin = dto.PGstin;
                    //entity.PStatecode = dto.PStatecode;
                    entity.PForceTcs = dto.PForceTcs;
                    entity.PTcsNotApplicable = dto.PTcsNotApplicable;
                    entity.PTcsAc = dto.PTcsAc;
                    entity.PVerificationStatus = dto.PVerificationStatus;
                    entity.PVerifiedLegalName = dto.PVerifiedLegalName;
                    entity.PVerifiedTradeName = dto.PVerifiedTradeName;
                    entity.PVerifiedAddress1 = dto.PVerifiedAddress1;
                    entity.PVerifiedAddress2 = dto.PVerifiedAddress2;
                    entity.PVerifiedAddress3 = dto.PVerifiedAddress3;
                    entity.PVerifiedAddress4 = dto.PVerifiedAddress4;
                    entity.PVerifiedLocation = dto.PVerifiedLocation;
                    entity.PVerifiedStateCode = dto.PVerifiedStateCode;
                    entity.PVerifiedPinCode = dto.PVerifiedPinCode;
                    entity.PVerifiedTaxType = dto.PVerifiedTaxType;
                    entity.PVerifiedStatus = dto.PVerifiedStatus;
                    entity.PTurnOver10Cr = dto.PTurnOver10Cr;
                    entity.PDoubleTdsRate = dto.PDoubleTdsRate;
                    entity.PDeclarationReceived = dto.PDeclarationReceived;
                    entity.PIecCode = dto.PIecCode;
                    entity.PArnNo = dto.PArnNo;
                    entity.PEmailId = dto.PEmailId;
                    entity.PPartyType = dto.PPartyType;
                    entity.PAuthPersonName = dto.PAuthPersonName;
                    entity.PAuthPersonDesig = dto.PAuthPersonDesig;
            var resData = await _repo.UpdateAsync(entity);
            if (resData != null)
            {
                response = resData;
            }
        }
        catch (Exception ex)
        {

            response.Code = "999";
            response.Success = false;
            response.Message = ex.Message;
        }
        return response;
    }
    #endregion

    #region DeleteAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id) 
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
    private static Sales_PartyDto MapToDto(Party e) => new()
    {
                PCode = e.PCode,
                PName = e.PName,
                PPrAdd = e.PPrAdd,
                PScAdd = e.PScAdd,
                PAcCode = e.PAcCode,
                PCity = e.PCity,
                PState = e.PState,
                PType = e.PType,
                PCommRate = e.PCommRate,
                PLock = e.PLock,
                PEccNo = e.PEccNo,
                PInternal = e.PInternal,
                PRateType = e.PRateType,
                PCreditSale = e.PCreditSale,
                PUpttNo = e.PUpttNo,
                PUpttDate = e.PUpttDate,
                PCstNo = e.PCstNo,
                PCstDate = e.PCstDate,
                PForm19No = e.PForm19No,
                PForm19Date = e.PForm19Date,
                PClass = e.PClass,
                PTdsRate = e.PTdsRate,
                PCommRateBag = e.PCommRateBag,
                PTInNo = e.PTInNo,
                PPhoneNo = e.PPhoneNo,
                PMobNo = e.PMobNo,
                PCreditAmountLimit = e.PCreditAmountLimit,
                PCreditDaysLimit = e.PCreditDaysLimit,
                PPanNumber = e.PPanNumber,
                POldAccode = e.POldAccode,
                PDltHead = e.PDltHead,
                PCcCODE = e.PCcCODE,
                PStaxApply = e.PStaxApply,
                PDistance = e.PDistance,
                PDefaultSaleType = e.PDefaultSaleType,
                PDefaultTaxType = e.PDefaultTaxType,
                PDefaultFrieghtRate = e.PDefaultFrieghtRate,
                PVatno = e.PVatno,
                //PCstno = e.PCstno,
                PStateCode = e.PStateCode,
                PBrate = e.PBrate,
                PSapPoNo = e.PSapPoNo,
                PSapPoDate = e.PSapPoDate,
                PGstin = e.PGstin,
                //PStatecode = e.PStatecode,
                PForceTcs = e.PForceTcs,
                PTcsNotApplicable = e.PTcsNotApplicable,
                PTcsAc = e.PTcsAc,
                PVerificationStatus = e.PVerificationStatus,
                PVerifiedLegalName = e.PVerifiedLegalName,
                PVerifiedTradeName = e.PVerifiedTradeName,
                PVerifiedAddress1 = e.PVerifiedAddress1,
                PVerifiedAddress2 = e.PVerifiedAddress2,
                PVerifiedAddress3 = e.PVerifiedAddress3,
                PVerifiedAddress4 = e.PVerifiedAddress4,
                PVerifiedLocation = e.PVerifiedLocation,
                PVerifiedStateCode = e.PVerifiedStateCode,
                PVerifiedPinCode = e.PVerifiedPinCode,
                PVerifiedTaxType = e.PVerifiedTaxType,
                PVerifiedStatus = e.PVerifiedStatus,
                PTurnOver10Cr = e.PTurnOver10Cr,
                PDoubleTdsRate = e.PDoubleTdsRate,
                PDeclarationReceived = e.PDeclarationReceived,
                PIecCode = e.PIecCode,
                PArnNo = e.PArnNo,
                PEmailId = e.PEmailId,
                PPartyType = e.PPartyType,
                PAuthPersonName = e.PAuthPersonName,
                PAuthPersonDesig = e.PAuthPersonDesig,
    };
    #endregion
}