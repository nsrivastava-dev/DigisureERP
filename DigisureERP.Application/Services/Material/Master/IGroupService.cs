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
public class IGroupService
{
    #region Initialization
    private readonly IIGroupRepository _repo;
    public IGroupService(IIGroupRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<IGroupExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new IGroupExportRow
        {
            IgCode = x.IgCode,
            IgName = x.IgName,
            IgAchead = x.IgAchead,
            IgLongName = x.IgLongName,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<IGroupLookupDto>> GetLookupAsync()
    {
        var _IGroup = await _repo.GetAllAsync();

        return _IGroup
            .OrderBy(x => x.IgCode)
            .Select(x => new IGroupLookupDto
            {
                id = x.IgCode,
                name = x.IgName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<IGroupDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<IGroupDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(CreateIGroupDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new IGroup
            {
                IgCode = dto.IgCode,
                IgName = dto.IgName,
                IgAchead = dto.IgAchead,
                IgLongName = dto.IgLongName,
            };
            var result = await _repo.AddAsync(entity);
            if (result != null)
            {
                res.Code = result.Code;
                res.Success = result.Success;
                res.Message = result.Message;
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

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(string id, UpdateIGroupDto dto)
    {
        var res = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("IGroup not found.");                    
            }
                    entity.IgName = dto.IgName;
                    entity.IgAchead = dto.IgAchead;
                    entity.IgLongName = dto.IgLongName;
            var resData = await _repo.UpdateAsync(entity);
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

    #endregion

    #region MapToDto
    private static IGroupDto MapToDto(IGroup e) => new()
    {
                IgCode = e.IgCode,
                IgName = e.IgName,
                IgAchead = e.IgAchead,
                IgLongName = e.IgLongName,
    };
    #endregion
}