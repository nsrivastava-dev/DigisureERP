using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Application.Interfaces.HRMS.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;
using Microsoft.VisualBasic;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.Application.Services.HRMS.Master;
public class DepartmentService
{
    #region Initialization
    private readonly IDepartmentRepository _repo;
    public DepartmentService(IDepartmentRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_DepartmentExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_DepartmentExportRow
        {
            DepartmentCode = x.DCode,
            DepartmentName = x.DName,
            LocationCode = x.DLocation.ToString(),
            LocationName = x.LocationName,
            HeadOfDepartment = x.DHead,
            ManPower = x.DManpower
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_DepartmentLookupDto>> GetLookupAsync()
    {
        var departments = await _repo.GetAllAsync();

        return departments
            .OrderBy(x => x.DCode)
            .Select(x => new HRMS_DepartmentLookupDto
            {
                id = x.DCode,
                name = x.DName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_DepartmentDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_DepartmentDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(HRMS_CreateDepartmentDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = new Department_Update
            {
                DCode = dto.DCode,
                DName = dto.DName,
                DManpower = dto.DManpower,
                DHead = dto.DHead,
                DLocation = dto.DLocation,
                DAcCode = dto.DAcCode,
                DDcHead = dto.DDcHead,
                DCcCode = dto.DCcCode,
                DPfDebit = dto.DPfDebit,
                DFinanceDcHead = dto.DFinanceDcHead,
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

    public async Task<CommonResponse> UpdateAsync(string id, HRMS_UpdateDepartmentDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
            {
                throw new InvalidOperationException("Department not found.");
            }
            Department_Update _Update = new Department_Update();
            _Update.DCode = id;
            _Update.DName = dto.DName;
            _Update.DManpower = dto.DManpower;
            _Update.DHead = dto.DHead;
            _Update.DLocation = dto.DLocation;
            _Update.DAcCode = dto.DAcCode;
            _Update.DDcHead = dto.DDcHead;
            _Update.DCcCode = dto.DCcCode;
            _Update.DPfDebit = dto.DPfDebit;
            _Update.DFinanceDcHead = dto.DFinanceDcHead;

            var resData = await _repo.UpdateAsync(_Update);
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
    private static HRMS_DepartmentDto MapToDto(Department e) => new()
    {
        DCode = e.DCode,
        DName = e.DName,
        DManpower = e.DManpower,
        DHead = e.DHead,
        DLocation = e.DLocation,
        DAcCode = e.DAcCode,
        DDcHead = e.DDcHead,
        DCcCode = e.DCcCode,
        DPfDebit = e.DPfDebit,
        DFinanceDcHead = e.DFinanceDcHead,
        LocationName = e.LocationName,
    };
    #endregion


}