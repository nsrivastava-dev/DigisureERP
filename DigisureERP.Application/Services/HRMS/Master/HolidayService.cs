using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Application.Interfaces.HRMS.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Services.HRMS.Master;        
public class HolidayService
{
    #region Initialization
    private readonly IHolidayRepository _repo;
    public HolidayService(IHolidayRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_HolidayExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_HolidayExportRow
        {
            Date = x.HyDate,
            Reason = x.HyReason,
            NumberOfDays = x.HyNoofdays,
            GudgetedHoliday = x.HyGudgetedholiday,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_HolidayLookupDto>> GetLookupAsync()
    {
        var holiday = await _repo.GetAllAsync();

        return holiday
            .OrderBy(x => x.HyDate)
            .Select(x => new HRMS_HolidayLookupDto
            {
                id = x.HyDate,
                name = x.HyReason
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_HolidayDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_HolidayDto?> GetByIdAsync(DateTime id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion


    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(HRMS_CreateHolidayDto dto)
    {
      var response = new CommonResponse();
       try
       {
            var entity = new Holiday
        {
             HyDate = dto.HyDate,
             HyReason = dto.HyReason,
             HyNoofdays = dto.HyNoofdays,
             HyGudgetedholiday = dto.HyGudgetedholiday,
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
    public async Task<CommonResponse> UpdateAsync(DateTime id, HRMS_UpdateHolidayDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("Holiday not found.");                    
            }
             entity.HyReason = dto.HyReason;
             entity.HyNoofdays = dto.HyNoofdays;
             entity.HyGudgetedholiday = dto.HyGudgetedholiday;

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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id)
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
    private static HRMS_HolidayDto MapToDto(Holiday e) => new()
    {
        HyDate = e.HyDate,
        HyReason = e.HyReason,
        HyNoofdays = e.HyNoofdays,
        HyGudgetedholiday = e.HyGudgetedholiday,
    };
    #endregion
}