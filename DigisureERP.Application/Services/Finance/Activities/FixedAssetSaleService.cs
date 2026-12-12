using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Services.Finance.Activities;

// == Fixed Asset Sale (Finance / Activities)
public class FixedAssetSaleService
{
    private readonly IFixedAssetSaleRepository _repo;
    public FixedAssetSaleService(IFixedAssetSaleRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<FixedAssetSaleDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetExportDataAsync
    public async Task<List<FixedAssetSaleExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new FixedAssetSaleExportRow
        {
            FsCode         = x.FsCode,
            FsDate         = x.FsDate,
            FsOrgValue     = x.FsOrgValue,
            FsSaleValue    = x.FsSaleValue,
            FsProfit       = x.FsProfit,
            FsQty          = x.FsQty,
            FsVType        = x.FsVType,
            FsVNumber      = x.FsVNumber,
            FsVDataperiod  = x.FsVDataperiod,
            FsNarration    = x.FsNarration,
            FsDepreOnOrg   = x.FsDepreOnOrg,
            FsOrgDepreDate = x.FsOrgDepreDate,
            FsParty        = x.FsParty,
            FsSalesTax     = x.FsSalesTax,
            FsPacks        = x.FsPacks,
            FsGatepass     = x.FsGatepass,
            FsTruck        = x.FsTruck,
            FsTransporter  = x.FsTransporter,
            FsBilty        = x.FsBilty,
        }).ToList();
    }
    #endregion

    #region GetByIdAsync
    public async Task<FixedAssetSaleDto?> GetByIdAsync(int fsCode, DateTime fsDate)
    {
        var row = await _repo.GetByIdAsync(fsCode, fsDate);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateFixedAssetSaleDto dto)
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
    public async Task<CommonResponse> UpdateAsync(int fsCode, DateTime fsDate, UpdateFixedAssetSaleDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(fsCode, fsDate)
                ?? throw new InvalidOperationException("Fixed Asset Sale entry not found.");

            entity.FsOrgValue     = dto.FsOrgValue;
            entity.FsSaleValue    = dto.FsSaleValue;
            entity.FsProfit       = dto.FsProfit;
            entity.FsDepreOnOrg   = dto.FsDepreOnOrg;
            entity.FsOrgDepreDate = dto.FsOrgDepreDate;
            entity.FsQty          = dto.FsQty;
            entity.FsNarration    = dto.FsNarration;
            entity.FsVDataperiod  = dto.FsVDataperiod;
            entity.FsVType        = dto.FsVType;
            entity.FsVNumber      = dto.FsVNumber;
            entity.FsPacks        = dto.FsPacks;
            entity.FsGatepass     = dto.FsGatepass;
            entity.FsTransporter  = dto.FsTransporter;
            entity.FsTruck        = dto.FsTruck;
            entity.FsBilty        = dto.FsBilty;
            entity.FsSalesTax     = dto.FsSalesTax;
            entity.FsParty        = dto.FsParty;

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
    public async Task<CommonResponse> DeleteAsync(int fsCode, DateTime fsDate)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(fsCode, fsDate);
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
    private static FixedAssetSaleDto MapToDto(FixedAssetSale e) => new()
    {
        FsCode         = e.FsCode,
        FsDate         = e.FsDate,
        FsOrgValue     = e.FsOrgValue,
        FsSaleValue    = e.FsSaleValue,
        FsProfit       = e.FsProfit,
        FsDepreOnOrg   = e.FsDepreOnOrg,
        FsOrgDepreDate = e.FsOrgDepreDate,
        FsQty          = e.FsQty,
        FsNarration    = e.FsNarration,
        FsVDataperiod  = e.FsVDataperiod,
        FsVType        = e.FsVType,
        FsVNumber      = e.FsVNumber,
        FsPacks        = e.FsPacks,
        FsGatepass     = e.FsGatepass,
        FsTransporter  = e.FsTransporter,
        FsTruck        = e.FsTruck,
        FsBilty        = e.FsBilty,
        FsSalesTax     = e.FsSalesTax,
        FsParty        = e.FsParty,
    };
    #endregion

    #region MapToEntity
    private static FixedAssetSale MapToEntity(CreateFixedAssetSaleDto dto) => new()
    {
        FsCode         = dto.FsCode,
        FsDate         = dto.FsDate,
        FsOrgValue     = dto.FsOrgValue,
        FsSaleValue    = dto.FsSaleValue,
        FsProfit       = dto.FsProfit,
        FsDepreOnOrg   = dto.FsDepreOnOrg,
        FsOrgDepreDate = dto.FsOrgDepreDate,
        FsQty          = dto.FsQty,
        FsNarration    = dto.FsNarration,
        FsVDataperiod  = dto.FsVDataperiod,
        FsVType        = dto.FsVType,
        FsVNumber      = dto.FsVNumber,
        FsPacks        = dto.FsPacks,
        FsGatepass     = dto.FsGatepass,
        FsTransporter  = dto.FsTransporter,
        FsTruck        = dto.FsTruck,
        FsBilty        = dto.FsBilty,
        FsSalesTax     = dto.FsSalesTax,
        FsParty        = dto.FsParty,
    };
    #endregion
}
