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
public class MGroupService
{
    #region Initialization
    private readonly IMGroupRepository _repo;
    public MGroupService(IMGroupRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<MGroupExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new MGroupExportRow
        {
            MgCode = x.MgCode,
            MgName = x.MgName,
            MgIgroup = x.MgIgroup,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<MGroupLookupDto>> GetLookupAsync()
    {
        var _MGroup = await _repo.GetAllAsync();

        return _MGroup
            .OrderBy(x => x.MgCode)
            .Select(x => new MGroupLookupDto
            {
                id = x.MgCode,
                name = x.MgIgroup
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<MGroupDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<MGroupDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(CreateMGroupDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = new MGroup
            {
                MgCode = dto.MgCode,
                MgName = dto.MgName,
                MgIgroup = dto.MgIgroup,
                MgOldCode = dto.MgOldCode,
                MgAchead = dto.MgAchead,
                MgCDetail = dto.MgCDetail,
                MgCCode = dto.MgCCode,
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
    public async Task<CommonResponse> UpdateAsync(string id, UpdateMGroupDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
            {
                throw new InvalidOperationException("MGroup not found.");
            }
            entity.MgName = dto.MgName;
            entity.MgIgroup = dto.MgIgroup;
            entity.MgOldCode = dto.MgOldCode;
            entity.MgAchead = dto.MgAchead;
            entity.MgCDetail = dto.MgCDetail;
            entity.MgCCode = dto.MgCCode;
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
    private static MGroupDto MapToDto(MGroup e) => new()
    {
                MgCode = e.MgCode,
                MgName = e.MgName,
                MgIgroup = e.MgIgroup,
                MgOldCode = e.MgOldCode,
                MgAchead = e.MgAchead,
                MgCDetail = e.MgCDetail,
                MgCCode = e.MgCCode,
    };
    #endregion
}