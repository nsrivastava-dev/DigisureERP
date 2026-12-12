using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Services.Finance.Activities;

// == Party Transaction (Finance / Activities)
public class PartyService
{
    private readonly IPartyRepository _repo;
    public PartyService(IPartyRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<PartyDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetLookupAsync
    public async Task<List<PartyLookupDto>> GetLookupAsync()
        => (await _repo.GetAllAsync())
            .OrderBy(x => x.PartyName)
            .Select(x => new PartyLookupDto { id = x.PartyCode.ToString(), name = x.PartyName })
            .ToList();
    #endregion

    #region GetExportDataAsync
    public async Task<List<PartyExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new PartyExportRow
        {
            PartyCode = x.PartyCode,
            PartyName = x.PartyName,
            City = x.City,
            State = x.State,
            AcCode = x.AcCode,
            PanNo = x.PanNo,
            Gstin = x.Gstin,
            Mobile = x.Mobile,
            Email = x.Email,
            IsLock = x.IsLock,
        }).ToList();
    }
    #endregion

    #region GetByIdAsync
    public async Task<PartyDto?> GetByIdAsync(int id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreatePartyDto dto)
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
    public async Task<CommonResponse> UpdateAsync(int id, UpdatePartyDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id)
           ?? throw new InvalidOperationException("Party not found.");

            entity.PartyName           = dto.PartyName;
            entity.PrimaryAddress      = dto.PrimaryAddress;
            entity.SecondaryAddress    = dto.SecondaryAddress;
            entity.City                = dto.City;
            entity.State               = dto.State;
            entity.StateCode           = dto.StateCode;
            entity.PinCode             = dto.PinCode;
            entity.RegdNumber          = dto.RegdNumber;
            entity.RegdDate            = dto.RegdDate;
            entity.PanNo               = dto.PanNo;
            entity.IsIndividual        = dto.IsIndividual;
            entity.IsNonCompany        = dto.IsNonCompany;
            entity.PartyTypeCode       = dto.PartyTypeCode;
            entity.Grade               = dto.Grade;
            entity.IsLock              = dto.IsLock;
            entity.IsSsi               = dto.IsSsi;
            entity.AcCode              = dto.AcCode;
            entity.TdsCode             = dto.TdsCode;
            entity.TdsRate             = dto.TdsRate;
            entity.WctAcCode           = dto.WctAcCode;
            entity.BeneficiaryAcNo     = dto.BeneficiaryAcNo;
            entity.IfscCode            = dto.IfscCode;
            entity.LstNo               = dto.LstNo;
            entity.CstNo               = dto.CstNo;
            entity.Sac                 = dto.Sac;
            entity.GstRate             = dto.GstRate;
            entity.Gstin               = dto.Gstin;
            entity.Mobile              = dto.Mobile;
            entity.Email               = dto.Email;
            entity.LandLineNo          = dto.LandLineNo;
            entity.SendSms             = dto.SendSms;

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
    public async Task<CommonResponse> DeleteAsync(int id)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(id);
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
    private static PartyDto MapToDto(Party e) => new()
    {
        PartyCode           = e.PartyCode,
        PartyName           = e.PartyName,
        PrimaryAddress      = e.PrimaryAddress,
        SecondaryAddress    = e.SecondaryAddress,
        AcCode              = e.AcCode,
        City                = e.City,
        State               = e.State,
        TdsCode             = e.TdsCode,
        PanNo               = e.PanNo,
        RegdNumber          = e.RegdNumber,
        RegdDate            = e.RegdDate,
        PartyTypeCode       = e.PartyTypeCode,
        IsIndividual        = e.IsIndividual,
        IsSale              = e.IsSale,
        IsPurchase          = e.IsPurchase,
        CommRate            = e.CommRate,
        Grade               = e.Grade,
        IsLock              = e.IsLock,
        IsSsi               = e.IsSsi,
        ExpRate             = e.ExpRate,
        IncRate             = e.IncRate,
        IsFormH             = e.IsFormH,
        GuardName           = e.GuardName,
        DepClass            = e.DepClass,
        NomName             = e.NomName,
        Dob                 = e.Dob,
        FreightRate         = e.FreightRate,
        DepoTran            = e.DepoTran,
        OldCode             = e.OldCode,
        StateCode           = e.StateCode,
        PinCode             = e.PinCode,
        EccNo               = e.EccNo,
        IsNonCompany        = e.IsNonCompany,
        TdsRate             = e.TdsRate,
        LstNo               = e.LstNo,
        CstNo               = e.CstNo,
        ChequeName          = e.ChequeName,
        MailId              = e.MailId,
        IfscCode            = e.IfscCode,
        BeneficiaryAcNo     = e.BeneficiaryAcNo,
        Mobile              = e.Mobile,
        Email               = e.Email,
        SendSms             = e.SendSms,
        WctAcCode           = e.WctAcCode,
        Sac                 = e.Sac,
        GstRate             = e.GstRate,
        Gstin               = e.Gstin,
        TurnOver10Cr        = e.TurnOver10Cr,
        DoubleTdsRate       = e.DoubleTdsRate,
        DeclarationReceived = e.DeclarationReceived,
        TanNo               = e.TanNo,
        LandLineNo          = e.LandLineNo,
    };
    #endregion

    #region MapToEntity
    private static Party MapToEntity(CreatePartyDto dto) => new()
    {
        PartyCode           = dto.PartyCode,
        PartyName           = dto.PartyName,
        PrimaryAddress      = dto.PrimaryAddress,
        SecondaryAddress    = dto.SecondaryAddress,
        City                = dto.City,
        State               = dto.State,
        StateCode           = dto.StateCode,
        PinCode             = dto.PinCode,
        RegdNumber          = dto.RegdNumber,
        RegdDate            = dto.RegdDate,
        PanNo               = dto.PanNo,
        IsIndividual        = dto.IsIndividual,
        IsNonCompany        = dto.IsNonCompany,
        PartyTypeCode       = dto.PartyTypeCode,
        Grade               = dto.Grade,
        IsLock              = dto.IsLock,
        IsSsi               = dto.IsSsi,
        AcCode              = dto.AcCode,
        TdsCode             = dto.TdsCode,
        TdsRate             = dto.TdsRate,
        WctAcCode           = dto.WctAcCode,
        BeneficiaryAcNo     = dto.BeneficiaryAcNo,
        IfscCode            = dto.IfscCode,
        LstNo               = dto.LstNo,
        CstNo               = dto.CstNo,
        Sac                 = dto.Sac,
        GstRate             = dto.GstRate,
        Gstin               = dto.Gstin,
        Mobile              = dto.Mobile,
        Email               = dto.Email,
        LandLineNo          = dto.LandLineNo,
        SendSms             = dto.SendSms,
    };
    #endregion
}
