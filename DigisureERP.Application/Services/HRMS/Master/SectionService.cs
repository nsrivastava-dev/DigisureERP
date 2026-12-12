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
public class SectionService
{
    #region Initialization
    private readonly ISectionRepository _repo;
    public SectionService(ISectionRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_SectionExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_SectionExportRow
        {
            SCode = x.SCode,
            SName = x.SName,
            SDepartment = x.SDepartment,
            SManpower = x.SManpower,
            SFestivalNotAllowed = x.SFestivalNotAllowed
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_SectionLookupDto>> GetLookupAsync()
    {
        var sections = await _repo.GetAllAsync();

        return sections
            .OrderBy(x => x.SCode)
            .Select(x => new HRMS_SectionLookupDto
            {
                id = x.SCode,
                name = x.SName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_SectionDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_SectionDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(HRMS_CreateSectionDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Section_Update
        {
            SCode = dto.SCode,
            SName = dto.SName,
            SDepartment = dto.SDepartment,
            SManpower = dto.SManpower,
            SFestivalNotAllowed = dto.SFestivalNotAllowed,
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
    public async Task<CommonResponse> UpdateAsync(string id, HRMS_UpdateSectionDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("Section not found.");                    
            }
            Section_Update _Update = new Section_Update();
            _Update.SCode = id;
            _Update.SName = dto.SName;
            _Update.SDepartment = dto.SDepartment;
            _Update.SManpower = dto.SManpower;
            _Update.SFestivalNotAllowed = dto.SFestivalNotAllowed;

            var resData = await _repo.UpdateAsync(_Update);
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
    private static HRMS_SectionDto MapToDto(Section e) => new()
    {
        SCode = e.SCode,
        SName = e.SName,
        SDepartment = e.SDepartment,
        SManpower = e.SManpower,
        SFestivalNotAllowed = e.SFestivalNotAllowed,
        DepartmentName = e.DepartmentName,
    };
    #endregion
}