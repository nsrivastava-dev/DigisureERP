using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Application.Services.Material.Master;        
public class ServiceCategoryService
{
    #region Initialization
    private readonly IServiceCategoryRepository _repo;
    public ServiceCategoryService(IServiceCategoryRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<ServiceCategoryExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new ServiceCategoryExportRow
        {
            ScCode = x.ScCode.ToString(),
            ScName = x.ScName,
            ScPercent= x.ScPercent.ToString(),
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<ServiceCategoryLookupDto>> GetLookupAsync()
    {
        var _ServiceCategory = await _repo.GetAllAsync();

        return _ServiceCategory
            .OrderBy(x => x.ScCode)
            .Select(x => new ServiceCategoryLookupDto
            {
                id = x.ScCode.ToString(),
                name = x.ScName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<ServiceCategoryDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<ServiceCategoryDto?> GetByIdAsync(short id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(CreateServiceCategoryDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = new ServiceCategory
            {
                ScCode = dto.ScCode,
                ScName = dto.ScName,
                ScPercent = dto.ScPercent,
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
    public async Task<CommonResponse> UpdateAsync(short id, UpdateServiceCategoryDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
            {
                throw new InvalidOperationException("ServiceCategory not found.");
            }
            entity.ScName = dto.ScName;
            entity.ScPercent = dto.ScPercent;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(short id)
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
    private static ServiceCategoryDto MapToDto(ServiceCategory e) => new()
    {
                ScCode = e.ScCode,
                ScName = e.ScName,
                ScPercent = e.ScPercent,
    };
    #endregion
}