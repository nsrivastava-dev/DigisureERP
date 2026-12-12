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
public class StatesService
{
    #region Initialization
    private readonly IStatesRepository _repo;
    public StatesService(IStatesRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<StatesExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new StatesExportRow
        {
            StCode = x.StCode.ToString(),
            StName = x.StName,

        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<StatesLookupDto>> GetLookupAsync()
    {
        var _States = await _repo.GetAllAsync();

        return _States
            .OrderBy(x => x.StCode)
            .Select(x => new StatesLookupDto
            {
                id = x.StCode.ToString(),
                name = x.StName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<StatesDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<StatesDto?> GetByIdAsync(short id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(CreateStatesDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new States
            {
                StCode = dto.StCode,
                StName = dto.StName,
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
    public async Task<CommonResponse> UpdateAsync(short id, UpdateStatesDto dto)
    {
        var res = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("States not found.");                    
            }
                    entity.StName = dto.StName;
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
    private static StatesDto MapToDto(States e) => new()
    {
                StCode = e.StCode,
                StName = e.StName,
    };
    #endregion
}