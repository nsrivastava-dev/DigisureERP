using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
using DigisureERP.Domain.Entities.Material.Master;

namespace DigisureERP.Application.Services.Finance.Master;

public class MainCostHeadService
{
    private readonly IMainCostHeadRepository _repo;
    public MainCostHeadService(IMainCostHeadRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<MainCostHeadDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    #region GetExportDataAsync
    public async Task<List<MainCostHeadExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();
        return data.Select(x => new MainCostHeadExportRow
        {
            MainCostHeadCode = x.MainCostHeadCode,
            MainCostHeadName = x.MainCostHeadName,
            MainCostHeadLongName = x.MainCostHeadLongName,
            MainCostHeadOldCode = x.MainCostHeadOldCode
        }).ToList();
    }
    #endregion
    #endregion

    #region GetByCodeAsync
    public async Task<MainCostHeadDto?> GetByCodeAsync(string code)
    {
        var row = await _repo.GetByCodeAsync(code);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateMainCostHeadDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new MainCostHead
            {
                MainCostHeadCode = dto.MainCostHeadCode,
                MainCostHeadName = dto.MainCostHeadName,
                MainCostHeadLongName = dto.MainCostHeadLongName,
                MainCostHeadOldCode = dto.MainCostHeadOldCode
            };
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
    public async Task<CommonResponse> UpdateAsync(string code, UpdateMainCostHeadDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByCodeAsync(code)
            ?? throw new InvalidOperationException("Main Cost Head not found.");

            entity.MainCostHeadName = dto.MainCostHeadName;
            entity.MainCostHeadLongName = dto.MainCostHeadLongName;
            entity.MainCostHeadOldCode = dto.MainCostHeadOldCode;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string code)
    {
        try
        {
            var resData = await _repo.DeleteAsync(code);
            if (resData != null && resData.Any()) return resData;

            return new List<CheckChildRecordsResultDto>
        {
            new() { Code = "999", Success = false, Message = "No response received from repository.", CanDelete = false }
        };
        }
        catch (Exception ex)
        {
            return new List<CheckChildRecordsResultDto>
        {
            new() { Code = "999", Success = false, Message = ex.Message, CanDelete = false }
        };
        }
    }
    #endregion

    #region MapToDto
    private static MainCostHeadDto MapToDto(MainCostHead e) => new()
    {
        MainCostHeadCode     = e.MainCostHeadCode,
        MainCostHeadName     = e.MainCostHeadName,
        MainCostHeadLongName = e.MainCostHeadLongName,
        MainCostHeadOldCode  = e.MainCostHeadOldCode
    };
    #endregion

}

public class DetailCostHeadService
{
    private readonly IDetailCostHeadRepository _repo;
    public DetailCostHeadService(IDetailCostHeadRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<DetailCostHeadDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    #region GetExportDataAsync
    public async Task<List<DetailCostHeadExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();
        return data.Select(x => new DetailCostHeadExportRow
        {
            DetailCostHeadCode = x.DetailCostHeadCode,
            DetailCostHeadName = x.DetailCostHeadName,
            DetailCostMainHead = x.DetailCostMainHead,
            DetailCostLongName = x.DetailCostLongName,
            DetailCostOldCode = x.DetailCostOldCode
        }).ToList();
    }
    #endregion
    #endregion

    #region GetByCodeAsync
    public async Task<DetailCostHeadDto?> GetByCodeAsync(string code)
    {
        var row = await _repo.GetByCodeAsync(code);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateDetailCostHeadDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new DetailCostHead
            {
                DetailCostHeadCode = dto.DetailCostHeadCode,
                DetailCostHeadName = dto.DetailCostHeadName,
                DetailCostMainHead = dto.DetailCostMainHead,
                DetailCostLongName = dto.DetailCostLongName,
                DetailCostOldCode = dto.DetailCostOldCode
            };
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
    public async Task<CommonResponse> UpdateAsync(string code, UpdateDetailCostHeadDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByCodeAsync(code)
           ?? throw new InvalidOperationException("Detail Cost Head not found.");

            entity.DetailCostHeadName = dto.DetailCostHeadName;
            entity.DetailCostMainHead = dto.DetailCostMainHead;
            entity.DetailCostLongName = dto.DetailCostLongName;
            entity.DetailCostOldCode = dto.DetailCostOldCode;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string code)
    {
        try
        {
            var resData = await _repo.DeleteAsync(code);
            if (resData != null && resData.Any()) return resData;

            return new List<CheckChildRecordsResultDto>
        {
            new() { Code = "999", Success = false, Message = "No response received from repository.", CanDelete = false }
        };
        }
        catch (Exception ex)
        {
            return new List<CheckChildRecordsResultDto>
        {
            new() { Code = "999", Success = false, Message = ex.Message, CanDelete = false }
        };
        }
    }
    #endregion


    #region MapToDto
    private static DetailCostHeadDto MapToDto(DetailCostHead e) => new()
    {
        DetailCostHeadCode = e.DetailCostHeadCode,
        DetailCostHeadName = e.DetailCostHeadName,
        DetailCostMainHead = e.DetailCostMainHead,
        DetailCostLongName = e.DetailCostLongName,
        DetailCostOldCode  = e.DetailCostOldCode
    };
    #endregion

    #region GetLookupAsync
    public async Task<List<DetailCostHeadLookupDto>> GetLookupAsync()
        => (await _repo.GetAllAsync())
            .OrderBy(x => x.DetailCostHeadCode)
            .Select(x => new DetailCostHeadLookupDto { id = x.DetailCostHeadCode, name = x.DetailCostHeadName })
            .ToList();
    #endregion
}

public class CostCentreService
{
    private readonly ICostCentreRepository _repo;
    public CostCentreService(ICostCentreRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<CostCentreDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    #region GetExportDataAsync
    public async Task<List<CostCentreExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();
        return data.Select(x => new CostCentreExportRow
        {
            CostCentreDetailHead = x.CostCentreDetailHead,
            CostCentreCode = x.CostCentreCode,
            CostCentreName = x.CostCentreName,
            CostCentreLongName = x.CostCentreLongName,
            CostCentreOldCode = x.CostCentreOldCode,
            CostCentreDrCellName = x.CostCentreDrCellName,
            CostCentreCrCellName = x.CostCentreCrCellName,
            CostCentreSheetName = x.CostCentreSheetName,
            CostCentreLock = x.CostCentreLock,
            CostCentreCost = x.CostCentreCost,
            CostCentreAllocable = x.CostCentreAllocable
        }).ToList();
    }
    #endregion
    #endregion

    #region GetByKeyAsync
    public async Task<CostCentreDto?> GetByKeyAsync(string detailHead, short code)
    {
        var row = await _repo.GetByKeyAsync(detailHead, code);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateCostCentreDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new CostCentre
            {
                CostCentreDetailHead = dto.CostCentreDetailHead,
                CostCentreCode = dto.CostCentreCode,
                CostCentreName = dto.CostCentreName,
                CostCentreLock = dto.CostCentreLock,
                CostCentreLongName = dto.CostCentreLongName,
                CostCentreOldCode = dto.CostCentreOldCode,
                CostCentreCost = dto.CostCentreCost,
                CostCentreAllocable = dto.CostCentreAllocable,
                CostCentreSheetName = dto.CostCentreSheetName,
                CostCentreDrCellName = dto.CostCentreDrCellName,
                CostCentreCrCellName = dto.CostCentreCrCellName
            };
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
    public async Task<CommonResponse> UpdateAsync(string detailHead, short code, UpdateCostCentreDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByKeyAsync(detailHead, code)
                    ?? throw new InvalidOperationException("Cost Centre not found.");
            entity.CostCentreName = dto.CostCentreName;
            entity.CostCentreLock = dto.CostCentreLock;
            entity.CostCentreLongName = dto.CostCentreLongName;
            entity.CostCentreOldCode = dto.CostCentreOldCode;
            entity.CostCentreCost = dto.CostCentreCost;
            entity.CostCentreAllocable = dto.CostCentreAllocable;
            entity.CostCentreSheetName = dto.CostCentreSheetName;
            entity.CostCentreDrCellName = dto.CostCentreDrCellName;
            entity.CostCentreCrCellName = dto.CostCentreCrCellName;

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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string detailHead, short code)
    {
        try
        {
            var resData = await _repo.DeleteAsync(detailHead, code);
            if (resData != null && resData.Any()) return resData;

            return new List<CheckChildRecordsResultDto>
        {
            new() { Code = "999", Success = false, Message = "No response received from repository.", CanDelete = false }
        };
        }
        catch (Exception ex)
        {
            return new List<CheckChildRecordsResultDto>
        {
            new() { Code = "999", Success = false, Message = ex.Message, CanDelete = false }
        };
        }
    }
    #endregion

    #region MapToDto
    private static CostCentreDto MapToDto(CostCentre e) => new()
    {
        CostCentreDetailHead = e.CostCentreDetailHead,
        CostCentreCode       = e.CostCentreCode,
        CostCentreName       = e.CostCentreName,
        CostCentreLock       = e.CostCentreLock,
        CostCentreLongName   = e.CostCentreLongName,
        CostCentreOldCode    = e.CostCentreOldCode,
        CostCentreCost       = e.CostCentreCost,
        CostCentreAllocable  = e.CostCentreAllocable,
        CostCentreSheetName  = e.CostCentreSheetName,
        CostCentreDrCellName = e.CostCentreDrCellName,
        CostCentreCrCellName = e.CostCentreCrCellName
    };
    #endregion
}
