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
public class RepCodeService
{
    #region Initialization
    private readonly IRepCodeRepository _repo;
    public RepCodeService(IRepCodeRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<RepCodeExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new RepCodeExportRow
        {
            //ColumnName1 = x.ColumnName1,
            //ColumnName2 = x.ColumnName2,
            //ColumnName3 = x.ColumnName3,
            //ColumnName4 = x.ColumnName4,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<RepCodeLookupDto>> GetLookupAsync()
    {
        var _RepCode = await _repo.GetAllAsync();

        return _RepCode
            .OrderBy(x => x.RpCode)
            .Select(x => new RepCodeLookupDto
            {
                id = x.RpCode.ToString(),
                name = x.RpName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<RepCodeDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<RepCodeDto?> GetByIdAsync(int id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(CreateRepCodeDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new RepCode
            {
                RpCode = dto.RpCode,
                RpName = dto.RpName,
                RpDesc = dto.RpDesc,
                RpAdnl = dto.RpAdnl,
            };
            var result =  await _repo.AddAsync(entity);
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
    public async Task<CommonResponse> UpdateAsync(int id, UpdateRepCodeDto dto)
    {
        var res = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("RepCode not found.");                    
            }
                    entity.RpName = dto.RpName;
                    entity.RpDesc = dto.RpDesc;
                    entity.RpAdnl = dto.RpAdnl;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id)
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
    private static RepCodeDto MapToDto(RepCode e) => new()
    {
                RpCode = e.RpCode,
                RpName = e.RpName,
                RpDesc = e.RpDesc,
                RpAdnl = e.RpAdnl,
    };
    #endregion
}