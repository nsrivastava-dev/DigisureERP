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
public class Material_CategoryService
{
    #region Initialization
    private readonly IMaterialCategoryRepository _repo;
    public Material_CategoryService(IMaterialCategoryRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<Material_CategoryExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new Material_CategoryExportRow
        {
            CgCode = x.CgCode,
            CgName = x.CgName,
            CgMgroup = x.CgMgroup,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<Material_CategoryLookupDto>> GetLookupAsync()
    {
        var _Category = await _repo.GetAllAsync();

        return _Category
            .OrderBy(x => x.CgCode)
            .Select(x => new Material_CategoryLookupDto
            {
                id = x.CgCode,
                name = x.CgName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Material_CategoryDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Material_CategoryDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Material_CreateCategoryDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = new Material_Category
            {
                CgCode = dto.CgCode,
                CgName = dto.CgName,
                CgMgroup = dto.CgMgroup,
                CgOldCode = dto.CgOldCode,
                CgAchead = dto.CgAchead,
                CgDtlCode = dto.CgDtlCode,
                CgCcCode = dto.CgCcCode,
                CgConsumptionAcCode = dto.CgConsumptionAcCode,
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
    public async Task<CommonResponse> UpdateAsync(string id, Material_UpdateCategoryDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
            {
                throw new InvalidOperationException("DepartmentBudget not found.");
            }
            entity.CgName = dto.CgName;
            entity.CgMgroup = dto.CgMgroup;
            entity.CgOldCode = dto.CgOldCode;
            entity.CgAchead = dto.CgAchead;
            entity.CgDtlCode = dto.CgDtlCode;
            entity.CgCcCode = dto.CgCcCode;
            entity.CgConsumptionAcCode = dto.CgConsumptionAcCode;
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
    private static Material_CategoryDto MapToDto(Material_Category e) => new()
    {
                CgCode = e.CgCode,
                CgName = e.CgName,
                CgMgroup = e.CgMgroup,
                CgOldCode = e.CgOldCode,
                CgAchead = e.CgAchead,
                CgDtlCode = e.CgDtlCode,
                CgCcCode = e.CgCcCode,
                CgConsumptionAcCode = e.CgConsumptionAcCode,
    };
    #endregion
}