using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;

namespace DigisureERP.Application.Services.Finance.Master;

// == Added By Jaya on 09.07.2026
public class CostOfProductionService
{
    private readonly ICostOfProductionRepository _repo;
    public CostOfProductionService(ICostOfProductionRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<CostOfProductionDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    #endregion

    #region GetExportDataAsync
    public async Task<List<CostOfProductionExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new CostOfProductionExportRow
        {
            CostOfProductionCode = x.CostOfProductionCode,
            CostOfProductionName = x.CostOfProductionName,
            CostOfProductionConsiderForCop = x.CostOfProductionConsiderForCop,
        }).ToList();
    }
    #endregion

    #region GetByIdAsync
    public async Task<CostOfProductionDto?> GetByIdAsync(short id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateCostOfProductionDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new CostOfProduction
            {
                CostOfProductionCode = dto.CostOfProductionCode,
                CostOfProductionName = dto.CostOfProductionName,
                CostOfProductionConsiderForCop = dto.CostOfProductionConsiderForCop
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
    public async Task<CommonResponse> UpdateAsync(short id, UpdateCostOfProductionDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id)
           ?? throw new InvalidOperationException("Cost of Production not found.");
            entity.CostOfProductionName = dto.CostOfProductionName;
            entity.CostOfProductionCode = dto.CostOfProductionCode;
            entity.CostOfProductionConsiderForCop = dto.CostOfProductionConsiderForCop;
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

    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(short id)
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
    private static CostOfProductionDto MapToDto(CostOfProduction e) => new()
    {
        CostOfProductionCode = e.CostOfProductionCode,
        CostOfProductionName = e.CostOfProductionName,
        CostOfProductionConsiderForCop = e.CostOfProductionConsiderForCop,
    };
    #endregion

    #region GetLookupAsync
    public async Task<List<CostOfProductionLookupDto>> GetLookupAsync()
        => (await _repo.GetAllAsync())
            .OrderBy(x => x.CostOfProductionCode)
            .Select(x => new CostOfProductionLookupDto { id = x.CostOfProductionCode.ToString(), name = x.CostOfProductionName })
            .ToList();
    #endregion
}
