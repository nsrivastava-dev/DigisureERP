using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Application.Interfaces.HRMS.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 26 Jun 2026
//============================================================================
namespace DigisureERP.Application.Services.HRMS.Master;        
public class LocationService
{
    #region Initialization
    private readonly ILocationRepository _repo;
    public LocationService(ILocationRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_LocationExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_LocationExportRow
        {
            LocationCode = x.LCode,
            LocationName = x.LName,
            ManPower = x.LManpower
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_LocationLookupDto>> GetLookupAsync()
    {
        var locations = await _repo.GetAllAsync();

        return locations
            .OrderBy(x => x.LCode)
            .Select(x => new HRMS_LocationLookupDto
            {
                id = x.LCode,
                name = x.LName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_LocationDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_LocationDto?> GetByIdAsync(int id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync    
    public async Task<CommonResponse> CreateAsync(HRMS_CreateLocationDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Location
        {
                LCode = dto.LCode,
                LName = dto.LName,
                LManpower = dto.LManpower,
        }; 
        var resData = await _repo.AddAsync(entity);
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

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(int id, HRMS_UpdateLocationDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
                throw new InvalidOperationException($"Location {id} not found.");

            entity.LCode = dto.LCode;
            entity.LName = dto.LName;
            entity.LManpower = dto.LManpower;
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
    private static HRMS_LocationDto MapToDto(Location e) => new()
    {
                LCode = e.LCode,
                LName = e.LName,
                LManpower = e.LManpower,
    };
    #endregion

    
}