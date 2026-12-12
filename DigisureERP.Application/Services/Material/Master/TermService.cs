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
public class TermService
{
    #region Initialization
    private readonly ITermRepository _repo;
    public TermService(ITermRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<TermExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new TermExportRow
        {
            TrCode = x.TrCode,
            TrName = x.TrName,
            TrSeq = x.TrSeq,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<TermLookupDto>> GetLookupAsync()
    {
        var _Term = await _repo.GetAllAsync();

        return _Term
            .OrderBy(x => x.TrCode)
            .Select(x => new TermLookupDto
            {
                id = x.TrCode,
                name = x.TrName,
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<TermDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<TermDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(CreateTermDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new Term
            {
                TrCode = dto.TrCode,
                TrName = dto.TrName,
                TrSeq = dto.TrSeq,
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
    public async Task<CommonResponse> UpdateAsync(string id, UpdateTermDto dto)
    {
        var res = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("Term not found.");                    
            }
                    entity.TrName = dto.TrName;
                    entity.TrSeq = dto.TrSeq;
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
    private static TermDto MapToDto(Term e) => new()
    {
                TrCode = e.TrCode,
                TrName = e.TrName,
                TrSeq = e.TrSeq,
    };
    #endregion
}