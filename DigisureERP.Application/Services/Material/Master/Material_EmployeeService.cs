using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;

namespace DigisureERP.Application.Services.Material.Master;

// == Added By Nitesh on 24.06.2026
public class Material_EmployeeService
{
    private readonly IMaterialEmployeeRepository _repo;
    public Material_EmployeeService(IMaterialEmployeeRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<Material_EmployeeDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    #endregion

    #region GetByIdAsync
    public async Task<Material_EmployeeDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(Material_CreateEmployeeDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new Material_Employee
            {
                EmployeeCode = dto.EmployeeCode,
                EmployeeName = dto.EmployeeName,
                FatherName = dto.FatherName,
                DepartmentCode = dto.DepartmentCode,
                DesignationName = dto.DesignationName,  
                IsApprover = dto.IsApprover,
                EmployeeType = dto.EmployeeType,
                EmployeeClass = dto.EmployeeClass,
                HODCode = dto.HODCode,
                Discontinued = dto.Discontinued
            };
            var result =  await _repo.AddAsync(entity);
            if(result != null)
            {
                res.Code = result.Code; 
                res.Success = result.Success;
                res.Message = result.Message;
            }
        }
        catch(Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }
    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(string id, Material_UpdateEmployeeDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id)
           ?? throw new InvalidOperationException("Employee not found.");
            entity.EmployeeName = dto.EmployeeName;
            entity.EmployeeCode = dto.EmployeeCode;
            entity.FatherName = dto.FatherName;
            entity.DepartmentCode = dto.DepartmentCode;
            entity.DesignationName = dto.DesignationName;
            entity.IsApprover = dto.IsApprover;
            entity.EmployeeType = dto.EmployeeType;
            entity.EmployeeClass = dto.EmployeeClass;
            entity.HODCode = dto.HODCode;
            entity.Discontinued = dto.Discontinued;
            var resData =  await _repo.UpdateAsync(entity);
            if (resData != null)
            {
                res.Code = resData.Code;
     
                res.Success = resData.Success;
                res.Message = resData.Message;
            }
        }
        catch (Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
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
    //public Task DeleteAsync(string id) => _repo.DeleteAsync(id);
    #endregion

    #region MapToDto
    private static Material_EmployeeDto MapToDto(Material_Employee e) => new()
    {
        EmployeeCode = e.EmployeeCode,
        EmployeeName = e.EmployeeName,
        FatherName = e.FatherName,
        DepartmentCode = e.DepartmentCode,
        DesignationName = e.DesignationName,
        IsApprover = e.IsApprover,
        EmployeeType = e.EmployeeType,
        EmployeeClass = e.EmployeeClass,
        HODCode = e.HODCode,
        Discontinued = e.Discontinued
    };
    #endregion
}