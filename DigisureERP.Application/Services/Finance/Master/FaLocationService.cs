using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Application.Services.Finance.Master;        
public class FaLocationService
{
    #region Initialization
    private readonly IFaLocationRepository _repo;
    public FaLocationService(IFaLocationRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<Finance_FaLocationExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new Finance_FaLocationExportRow
        {
            LCode = x.LCode,
            LName = x.LName,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<Finance_FaLocationLookupDto>> GetLookupAsync()
    {
        var _FaLocation = await _repo.GetAllAsync();

        return _FaLocation
            .OrderBy(x => x.LCode)
            .Select(x => new Finance_FaLocationLookupDto
            {
                id = x.LCode,
                name = x.LName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Finance_FaLocationDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Finance_FaLocationDto?> GetByIdAsync(byte id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Finance_CreateFaLocationDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new FaLocation
            {
                        LCode = dto.LCode,
                        LName = dto.LName,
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
    public async Task<CommonResponse> UpdateAsync(byte id, Finance_UpdateFaLocationDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("FaLocation not found.");                    
            }
                    entity.LName = dto.LName;
            var resData = await _repo.UpdateAsync(entity);
            if (resData != null)
            {
                response.Code = resData.Code;
                response.Success = resData.Success;
                response.Message = resData.Message;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(byte id)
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
    private static Finance_FaLocationDto MapToDto(FaLocation e) => new()
    {
                LCode = e.LCode,
                LName = e.LName,
    };
    #endregion
}