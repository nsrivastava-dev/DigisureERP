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
public class DesignationService
{
    #region Initialization
    private readonly IDesignationRepository _repo;
    public DesignationService(IDesignationRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_DesignationExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_DesignationExportRow
        {
            DesignationCode = x.DgCode,
            DesignationName = x.DgName,
            Class = x.DgClass,
            ManPower = x.DgManpower,
            MinimumExperiance = x.DgExpMin,
            IdealExperiance = x.DgExpIdeal,
            ProfessionalExperiance = x.DgExpPref
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_DesignationLookupDto>> GetLookupAsync()
    {
        var designations = await _repo.GetAllAsync();

        return designations
            .OrderBy(x => x.DgCode)
            .Select(x => new HRMS_DesignationLookupDto
            {
                id = x.DgCode,
                name = x.DgName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_DesignationDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_DesignationDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(HRMS_CreateDesignationDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = new Designation
            {
                DgCode = dto.DgCode,
                DgName = dto.DgName,
                DgClass = dto.DgClass,
                DgManpower = dto.DgManpower,
                DgExpMin = dto.DgExpMin,
                DgExpIdeal = dto.DgExpIdeal,
                DgExpPref = dto.DgExpPref,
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
    public async Task<CommonResponse> UpdateAsync(string id, HRMS_UpdateDesignationDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
            {
                throw new InvalidOperationException("Designation not found.");
            }
            entity.DgName = dto.DgName;
            entity.DgClass = dto.DgClass;
            entity.DgManpower = dto.DgManpower;
            entity.DgExpMin = dto.DgExpMin;
            entity.DgExpIdeal = dto.DgExpIdeal;
            entity.DgExpPref = dto.DgExpPref;
            var resData = await _repo.UpdateAsync(entity);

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
    private static HRMS_DesignationDto MapToDto(Designation e) => new()
    {
        DgCode = e.DgCode,
        DgName = e.DgName,
        DgClass = e.DgClass,
        DgManpower = e.DgManpower,
        DgExpMin = e.DgExpMin,
        DgExpIdeal = e.DgExpIdeal,
        DgExpPref = e.DgExpPref,
    };
    #endregion
}