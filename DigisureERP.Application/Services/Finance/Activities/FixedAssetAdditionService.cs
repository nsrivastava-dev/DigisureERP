using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Services.Finance.Activities;

// == Fixed Asset Addition (Finance / Activities)
public class FixedAssetAdditionService
{
    private readonly IFixedAssetAdditionRepository _repo;
    public FixedAssetAdditionService(IFixedAssetAdditionRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<FixedAssetAdditionDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetExportDataAsync
    public async Task<List<FixedAssetAdditionExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new FixedAssetAdditionExportRow
        {
            FtCode      = x.FtCode,
            FtDate      = x.FtDate,
            FtValue     = x.FtValue,
            FtQty       = x.FtQty,
            FtVType     = x.FtVType,
            FtVNumber   = x.FtVNumber,
            FtNarration = x.FtNarration,
            FtSupplier  = x.FtSupplier,
            FtGiNo      = x.FtGiNo,
            FtBillNo    = x.FtBillNo,
            FtBillDate  = x.FtBillDate,
        }).ToList();
    }
    #endregion

    #region GetByIdAsync
    public async Task<FixedAssetAdditionDto?> GetByIdAsync(int ftCode, DateTime ftDate)
    {
        var row = await _repo.GetByIdAsync(ftCode, ftDate);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateFixedAssetAdditionDto dto)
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
    public async Task<CommonResponse> UpdateAsync(int ftCode, DateTime ftDate, UpdateFixedAssetAdditionDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(ftCode, ftDate)
                ?? throw new InvalidOperationException("Fixed Asset Addition entry not found.");

            entity.FtValue        = dto.FtValue;
            entity.FtQty          = dto.FtQty;
            entity.FtNarration    = dto.FtNarration;
            entity.FtVType        = dto.FtVType;
            entity.FtVNumber      = dto.FtVNumber;
            entity.FtSupplier     = dto.FtSupplier;
            entity.FtGiNo         = dto.FtGiNo;
            entity.FtBillNo       = dto.FtBillNo;
            entity.FtBillDate     = dto.FtBillDate;
            entity.FtVDataperiod  = dto.FtVDataperiod;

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
    public async Task<CommonResponse> DeleteAsync(int ftCode, DateTime ftDate)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(ftCode, ftDate);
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
    private static FixedAssetAdditionDto MapToDto(FixedAssetAddition e) => new()
    {
        FtCode        = e.FtCode,
        FtDate        = e.FtDate,
        FtValue       = e.FtValue,
        FtQty         = e.FtQty,
        FtNarration   = e.FtNarration,
        FtVType       = e.FtVType,
        FtVNumber     = e.FtVNumber,
        FtSupplier    = e.FtSupplier,
        FtGiNo        = e.FtGiNo,
        FtBillNo      = e.FtBillNo,
        FtBillDate    = e.FtBillDate,
        FtVDataperiod = e.FtVDataperiod,
    };
    #endregion

    #region MapToEntity
    private static FixedAssetAddition MapToEntity(CreateFixedAssetAdditionDto dto) => new()
    {
        FtCode        = dto.FtCode,
        FtDate        = dto.FtDate,
        FtValue       = dto.FtValue,
        FtQty         = dto.FtQty,
        FtNarration   = dto.FtNarration,
        FtVType       = dto.FtVType,
        FtVNumber     = dto.FtVNumber,
        FtSupplier    = dto.FtSupplier,
        FtGiNo        = dto.FtGiNo,
        FtBillNo      = dto.FtBillNo,
        FtBillDate    = dto.FtBillDate,
        FtVDataperiod = dto.FtVDataperiod,
    };
    #endregion
}
