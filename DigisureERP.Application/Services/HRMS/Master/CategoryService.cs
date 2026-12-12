using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Application.Interfaces.HRMS.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.Application.Services.HRMS.Master;        
public class CategoryService
{
    #region Initialization
    private readonly ICategoryRepository _repo;
    public CategoryService(ICategoryRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_CategoryExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_CategoryExportRow
        {
            CategoryCode = x.CCode,
            CategoryName = x.CName,
            ManPower = x.CManpower,
            MinimumExperiance = x.CExpMin,
            IdealExperiance = x.CExpIdeal,
            ProfessionalExperiance = x.CExpPref,
            PFLimitFlag = x.CPfLimitFlag,
            DailyPaid = x.CDailyPaid,
            DailyPaidRate = x.CDailyPaidRate,
            NoHolidayOnRest = x.CNoHolidayOnRest,
            PFAmount = x.CPfAmount,
            BonusPercent = x.CBonusPercent
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_CategoryLookupDto>> GetLookupAsync()
    {
        var category = await _repo.GetAllAsync();

        return category
            .OrderBy(x => x.CCode)
            .Select(x => new HRMS_CategoryLookupDto
            {
                id = x.CCode,
                name = x.CName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_CategoryDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_CategoryDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(HRMS_CreateCategoryDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Category
            {
                CCode = dto.CCode,
                CName = dto.CName,
                CManpower = dto.CManpower,
                CExpMin = dto.CExpMin,
                CExpIdeal = dto.CExpIdeal,
                CExpPref = dto.CExpPref,
                CPfLimitFlag = dto.CPfLimitFlag,
                CDailyPaid = dto.CDailyPaid,
                CDailyPaidRate = dto.CDailyPaidRate,
                CNoHolidayOnRest = dto.CNoHolidayOnRest,
                CPfAmount = dto.CPfAmount,
                CBonusPercent = dto.CBonusPercent,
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
    public async Task<CommonResponse> UpdateAsync(string id, HRMS_UpdateCategoryDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
            {
                throw new InvalidOperationException("Category not found.");
            }
            entity.CName = dto.CName;
            entity.CManpower = dto.CManpower;
            entity.CExpMin = dto.CExpMin;
            entity.CExpIdeal = dto.CExpIdeal;
            entity.CExpPref = dto.CExpPref;
            entity.CPfLimitFlag = dto.CPfLimitFlag;
            entity.CDailyPaid = dto.CDailyPaid;
            entity.CDailyPaidRate = dto.CDailyPaidRate;
            entity.CNoHolidayOnRest = dto.CNoHolidayOnRest;
            entity.CPfAmount = dto.CPfAmount;
            entity.CBonusPercent = dto.CBonusPercent;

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
    private static HRMS_CategoryDto MapToDto(Category e) => new()
    {
                CCode = e.CCode,
                CName = e.CName,
                CManpower = e.CManpower,
                CExpMin = e.CExpMin,
                CExpIdeal = e.CExpIdeal,
                CExpPref = e.CExpPref,
                CPfLimitFlag = e.CPfLimitFlag,
                CDailyPaid = e.CDailyPaid,
                CDailyPaidRate = e.CDailyPaidRate,
                CNoHolidayOnRest = e.CNoHolidayOnRest,
                CPfAmount = e.CPfAmount,
                CBonusPercent = e.CBonusPercent,
    };
    #endregion
}