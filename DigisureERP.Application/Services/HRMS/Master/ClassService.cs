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
public class ClassService
{
    #region Initialization
    private readonly IClassRepository _repo;
    public ClassService(IClassRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_ClassExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_ClassExportRow
        {
            ClassCode = x.ClCode,
            ClassName = x.ClName,
            SalaryPayableAcCode = x.ClSalaryPayableAcCode,
            SalaryRoundingAcCode = x.ClSalaryRoundingAcCode
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_ClassLookupDto>> GetLookupAsync()
    {
        var classs = await _repo.GetAllAsync();

        return classs
            .OrderBy(x => x.ClCode)
            .Select(x => new HRMS_ClassLookupDto
            {
                id = x.ClCode,
                name = x.ClName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_ClassDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_ClassDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(HRMS_CreateClassDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Class
            {
                ClCode = dto.ClCode,
                ClName = dto.ClName,
                ClSalaryPayableAcCode = dto.ClSalaryPayableAcCode,
                ClSalaryRoundingAcCode = dto.ClSalaryRoundingAcCode,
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
    public async Task<CommonResponse> UpdateAsync(string id, HRMS_UpdateClassDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
            {
                throw new InvalidOperationException("Class not found.");
            }
            entity.ClName = dto.ClName;
            entity.ClSalaryPayableAcCode = dto.ClSalaryPayableAcCode;
            entity.ClSalaryRoundingAcCode = dto.ClSalaryRoundingAcCode;            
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
    private static HRMS_ClassDto MapToDto(Class e) => new()
    {
        ClCode = e.ClCode,
        ClName = e.ClName,
        ClSalaryPayableAcCode = e.ClSalaryPayableAcCode,
        ClSalaryRoundingAcCode = e.ClSalaryRoundingAcCode,
    };
    #endregion
}