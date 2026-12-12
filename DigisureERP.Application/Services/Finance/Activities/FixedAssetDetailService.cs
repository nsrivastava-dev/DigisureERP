using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Services.Finance.Activities;

// == Fixed Asset Detail (Finance / Activities)
public class FixedAssetDetailService
{
    private readonly IFixedAssetDetailRepository _repo;
    public FixedAssetDetailService(IFixedAssetDetailRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<FixedAssetDetailDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetExportDataAsync
    public async Task<List<FixedAssetDetailExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new FixedAssetDetailExportRow
        {
            FdCode     = x.FdCode,
            FdDate     = x.FdDate,
            FdPrdDepri = x.FdPrdDepri,
            FdDateFrom = x.FdDateFrom,
            FdVType    = x.FdVType,
            FdVNumber  = x.FdVNumber,
        }).ToList();
    }
    #endregion

    #region GetByIdAsync
    public async Task<FixedAssetDetailDto?> GetByIdAsync(int fdCode, DateTime fdDate)
    {
        var row = await _repo.GetByIdAsync(fdCode, fdDate);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateFixedAssetDetailDto dto)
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
    public async Task<CommonResponse> UpdateAsync(int fdCode, DateTime fdDate, UpdateFixedAssetDetailDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(fdCode, fdDate)
                ?? throw new InvalidOperationException("Fixed Asset Detail entry not found.");

            entity.FdPrdDepri    = dto.FdPrdDepri;
            entity.FdDateFrom    = dto.FdDateFrom;
            entity.FdVType       = dto.FdVType;
            entity.FdVNumber     = dto.FdVNumber;
            entity.FdVDataperiod = dto.FdVDataperiod;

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
    public async Task<CommonResponse> DeleteAsync(int fdCode, DateTime fdDate)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(fdCode, fdDate);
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
    private static FixedAssetDetailDto MapToDto(FixedAssetDetail e) => new()
    {
        FdCode        = e.FdCode,
        FdDate        = e.FdDate,
        FdPrdDepri    = e.FdPrdDepri,
        FdDateFrom    = e.FdDateFrom,
        FdVType       = e.FdVType,
        FdVNumber     = e.FdVNumber,
        FdVDataperiod = e.FdVDataperiod,
    };
    #endregion

    #region MapToEntity
    private static FixedAssetDetail MapToEntity(CreateFixedAssetDetailDto dto) => new()
    {
        FdCode        = dto.FdCode,
        FdDate        = dto.FdDate,
        FdPrdDepri    = dto.FdPrdDepri,
        FdDateFrom    = dto.FdDateFrom,
        FdVType       = dto.FdVType,
        FdVNumber     = dto.FdVNumber,
        FdVDataperiod = dto.FdVDataperiod,
    };
    #endregion
}
