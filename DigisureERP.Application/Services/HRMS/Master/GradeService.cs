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
public class GradeService
{
    #region Initialization
    private readonly IGradeRepository _repo;
    public GradeService(IGradeRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_GradeExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_GradeExportRow
        {
            GradeCode = x.GCode,
            GradeName = x.GName,
            Initial = x.GInitial,
            Increment = x.G1incr,
            Salary = x.G1sal,
            Increment2 = x.G2incr,
            Salary2 = x.G2sal,
            Increment3 = x.G3incr,
            Salary3 = x.G3sal,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_GradeLookupDto>> GetLookupAsync()
    {
        var grades = await _repo.GetAllAsync();

        return grades
            .OrderBy(x => x.GCode)
            .Select(x => new HRMS_GradeLookupDto
            {
                id = x.GCode,
                name = x.GName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_GradeDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_GradeDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync    
    public async Task<CommonResponse> CreateAsync(HRMS_CreateGradeDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = new Grade
            {
                GCode = dto.GCode,
                GName = dto.GName,
                GInitial = dto.GInitial,
                G1incr = dto.G1incr,
                G1sal = dto.G1sal,
                G2incr = dto.G2incr,
                G2sal = dto.G2sal,
                G3incr = dto.G3incr,
                G3sal = dto.G3sal,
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
    public async Task<CommonResponse> UpdateAsync(string id, HRMS_UpdateGradeDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
            {
                throw new InvalidOperationException("Grade not found.");
            }
        entity.GInitial = dto.GInitial;
        entity.G1incr = dto.G1incr;
        entity.G1sal = dto.G1sal;
        entity.G2incr = dto.G2incr;
        entity.G2sal = dto.G2sal;
        entity.G3incr = dto.G3incr;
        entity.G3sal = dto.G3sal;
        entity.GName = dto.GName;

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
    private static HRMS_GradeDto MapToDto(Grade e) => new()
    {
        GCode = e.GCode,
        GInitial = e.GInitial,
        G1incr = e.G1incr,
        G1sal = e.G1sal,
        G2incr = e.G2incr,
        G2sal = e.G2sal,
        G3incr = e.G3incr,
        G3sal = e.G3sal,
        GName = e.GName,
    };
    #endregion
}