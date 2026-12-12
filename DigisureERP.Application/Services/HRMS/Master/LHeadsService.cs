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
public class LHeadsService
{
    #region Initialization
    private readonly ILHeadsRepository _repo;
    public LHeadsService(ILHeadsRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_LHeadsExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_LHeadsExportRow
        {
            LeaveHeadCode = x.LhCode,
            LeaveHeadName = x.LhName,
            HalfDay = x.LhHalfDay,
            MarkRest = x.LhMarkRest,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_LHeadsLookupDto>> GetLookupAsync()
    {
        var lHeads = await _repo.GetAllAsync();

        return lHeads
            .OrderBy(x => x.LhCode)
            .Select(x => new HRMS_LHeadsLookupDto
            {
                id = x.LhCode,
                name = x.LhName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_LHeadsDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_LHeadsDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion


    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(HRMS_CreateLHeadsDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new LHeads
        {
                    LhCode = dto.LhCode,
                    LhName = dto.LhName,
                    LhHalfDay = dto.LhHalfDay,
                    LhMarkRest = dto.LhMarkRest,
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
    public async Task<CommonResponse> UpdateAsync(string id, HRMS_UpdateLHeadsDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);     
            if (entity == null)
            {
                throw new InvalidOperationException("LHeads not found.");                    
            }
                    entity.LhName = dto.LhName;
                    entity.LhHalfDay = dto.LhHalfDay;
                    entity.LhMarkRest = dto.LhMarkRest;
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
    private static HRMS_LHeadsDto MapToDto(LHeads e) => new()
    {
                LhCode = e.LhCode,
                LhName = e.LhName,
                LhHalfDay = e.LhHalfDay,
                LhMarkRest = e.LhMarkRest,
    };
    #endregion
}