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
public class ShiftService
{
    #region Initialization
    private readonly IShiftRepository _repo;
    public ShiftService(IShiftRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_ShiftExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_ShiftExportRow
        {
            ShiftCode = x.StCode,
            ShiftName = x.StName,
            StartStart = x.StStart,
            StartEnd = x.StEnd,
            BreakStart = x.StBreakStart,
            BreakEnd = x.StBreakEnd,
            GeneralShift = x.StGeneralShift,
            NextShift = x.StNextShift,
            BreakApplicable = x.StBreakApplicable,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_ShiftLookupDto>> GetLookupAsync()
    {
        var shift = await _repo.GetAllAsync();

        return shift
            .OrderBy(x => x.StCode)
            .Select(x => new HRMS_ShiftLookupDto
            {
                id = x.StCode,
                name = x.StName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_ShiftDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_ShiftDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(HRMS_CreateShiftDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Shift
        {
                    StCode = dto.StCode,
                    StName = dto.StName,
                    StStart = dto.StStart,
                    StEnd = dto.StEnd,
                    StBreakStart = dto.StBreakStart,
                    StBreakEnd = dto.StBreakEnd,
                    StGeneralShift = dto.StGeneralShift,
                    StNextShift = dto.StNextShift,
                    StBreakApplicable = dto.StBreakApplicable,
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
    public async Task<CommonResponse> UpdateAsync(string id, HRMS_UpdateShiftDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);           
            if (entity == null)
            {
                throw new InvalidOperationException("Shift not found.");                    
            }
                    entity.StName = dto.StName;
                    entity.StStart = dto.StStart;
                    entity.StEnd = dto.StEnd;
                    entity.StBreakStart = dto.StBreakStart;
                    entity.StBreakEnd = dto.StBreakEnd;
                    entity.StGeneralShift = dto.StGeneralShift;
                    entity.StNextShift = dto.StNextShift;
                    entity.StBreakApplicable = dto.StBreakApplicable;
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
    private static HRMS_ShiftDto MapToDto(Shift e) => new()
    {
                StCode = e.StCode,
                StName = e.StName,
                StStart = e.StStart,
                StEnd = e.StEnd,
                StBreakStart = e.StBreakStart,
                StBreakEnd = e.StBreakEnd,
                StGeneralShift = e.StGeneralShift,
                StNextShift = e.StNextShift,
                StBreakApplicable = e.StBreakApplicable,
    };
    #endregion
}