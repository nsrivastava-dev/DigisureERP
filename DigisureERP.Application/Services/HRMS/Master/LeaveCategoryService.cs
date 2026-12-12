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
public class LeaveCategoryService
{
    #region Initialization
    private readonly ILeaveCategoryRepository _repo;
    public LeaveCategoryService(ILeaveCategoryRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_LeaveCategoryExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_LeaveCategoryExportRow
        {
            LeaveCategoryCode = x.LcCode,
            LeaveCategoryName = x.LcName,
            SickLeaveNotAllowed = x.LcSlNotAllow,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_LeaveCategoryLookupDto>> GetLookupAsync()
    {
        var leaveCategory = await _repo.GetAllAsync();

        return leaveCategory
            .OrderBy(x => x.LcCode)
            .Select(x => new HRMS_LeaveCategoryLookupDto
            {
                id = x.LcCode,
                name = x.LcName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_LeaveCategoryDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_LeaveCategoryDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(HRMS_CreateLeaveCategoryDto dto)
    {
       var response = new CommonResponse();
        try
         {
            var entity = new LeaveCategory
           {

                    LcCode = dto.LcCode,
                    LcName = dto.LcName,
                    LcSlNotAllow = dto.LcSlNotAllow,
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
    public async Task<CommonResponse> UpdateAsync(string id, HRMS_UpdateLeaveCategoryDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);        
            if (entity == null)
            {
                throw new InvalidOperationException("LeaveCategory not found.");                    
            }
             entity.LcName = dto.LcName;
             entity.LcSlNotAllow = dto.LcSlNotAllow;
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
    private static HRMS_LeaveCategoryDto MapToDto(LeaveCategory e) => new()
    {
                LcCode = e.LcCode,
                LcName = e.LcName,
                LcSlNotAllow = e.LcSlNotAllow,
    };
    #endregion
}