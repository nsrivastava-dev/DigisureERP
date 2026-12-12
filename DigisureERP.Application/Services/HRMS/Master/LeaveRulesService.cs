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
public class LeaveRulesService
{
    #region Initialization
    private readonly ILeaveRulesRepository _repo;
    public LeaveRulesService(ILeaveRulesRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_LeaveRulesExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_LeaveRulesExportRow
        {
            Category = x.LrCategory,
            Leave = x.LrLeave,
            MaxLeave = x.LrMax,
            Interval = x.LrInterval,
            Working = x.LrWorking,
            Carry = x.LrCarry,
            Excess = x.LrExcess,
            Encash = x.LrEncash,
            ExpiryDate = x.LrExpDate,
            CRBefore = x.LrCrBefore,
            StartActive = x.LrStartActive,
            MaxCF = x.LrMaxCf,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_LeaveRulesLookupDto>> GetLookupAsync()
    {
        var leaveRules = await _repo.GetAllAsync();

        return leaveRules
            .OrderBy(x => x.LrCategory)
            .Select(x => new HRMS_LeaveRulesLookupDto
            {
                id = x.LrCategory,
                name = x.LrLeave
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_LeaveRulesDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_LeaveRulesDto?> GetByIdAsync(string lrCategory, string lrLeave)
    {
        var row = await _repo.GetByIdAsync(lrCategory, lrLeave);
        return row is null ? null : MapToDto(row);
    }
    #endregion
    

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(HRMS_CreateLeaveRulesDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new LeaveRules_Update
            {
                LrCategory = dto.LrCategory,
                LrLeave = dto.LrLeave,
                LrMax = dto.LrMax,
                LrMaxCf = dto.LrMaxCf,
                LrInterval = dto.LrInterval,
                LrWorking = dto.LrWorking,
                LrCarry = dto.LrCarry,
                LrExcess = dto.LrExcess,
                LrEncash = dto.LrEncash,
                LrCrBefore = dto.LrCrBefore,
                LrStartActive = dto.LrStartActive,
                LrExpDate = dto.LrExpDate,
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
    public async Task<CommonResponse> UpdateAsync(string lrCategory, string lrLeave, HRMS_UpdateLeaveRulesDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity_get = await _repo.GetByIdAsync(lrCategory, lrLeave);

            if (entity_get == null)
            {
                throw new InvalidOperationException("LeaveRules not found.");
            }
            LeaveRules_Update entity = new LeaveRules_Update();
            entity.LrCategory = lrCategory; 
            entity.LrLeave = lrLeave;
            entity.LrMax = dto.LrMax;
            entity.LrInterval = dto.LrInterval;
            entity.LrWorking = dto.LrWorking;
            entity.LrCarry = dto.LrCarry;
            entity.LrExcess = dto.LrExcess;
            entity.LrEncash = dto.LrEncash;
            entity.LrExpDate = dto.LrExpDate;
            entity.LrCrBefore = dto.LrCrBefore;
            entity.LrStartActive = dto.LrStartActive;
            entity.LrMaxCf = dto.LrMaxCf;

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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string lrCategory, string lrLeave)
    {
        try
        {
            var resData = await _repo.DeleteAsync(lrCategory, lrLeave);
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
    private static HRMS_LeaveRulesDto MapToDto(LeaveRules e) => new()
    {
        LrCategory = e.LrCategory,
        LrLeave = e.LrLeave,
        LrMax = e.LrMax,
        LrInterval = e.LrInterval,
        LrWorking = e.LrWorking,
        LrCarry = e.LrCarry,
        LrExcess = e.LrExcess,
        LrEncash = e.LrEncash,
        LrExpDate = e.LrExpDate,
        LrCrBefore = e.LrCrBefore,
        LrStartActive = e.LrStartActive,
        LrMaxCf = e.LrMaxCf,
        LeaveHeadName = e.LeaveHeadName,
        LeaveCategoryName = e.LeaveCategoryName,
    };
    #endregion
}