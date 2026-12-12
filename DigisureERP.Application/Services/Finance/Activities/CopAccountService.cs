using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Services.Finance.Activities;

public class CopAccountService
{
    private readonly ICopAccountRepository _repo;
    public CopAccountService(ICopAccountRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<CopAccountDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetExportDataAsync
    public async Task<List<CopAccountExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new CopAccountExportRow
        {
            CaCop = x.CaCop,
            CaAcCode = x.CaAcCode,
        }).ToList();
    }
    #endregion

    #region GetByIdAsync
    public async Task<CopAccountDto?> GetByIdAsync(short caCop, string caAcCode)
    {
        var row = await _repo.GetByIdAsync(caCop, caAcCode);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateCopAccountDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = MapToEntity(dto);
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
    public async Task<CommonResponse> UpdateAsync(short oldCaCop, string oldCaAcCode, UpdateCopAccountDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var result = await _repo.UpdateAsync(oldCaCop, oldCaAcCode, dto.CaCop, dto.CaAcCode);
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

    #region DeleteAsync
    public async Task<CommonResponse> DeleteAsync(short caCop, string caAcCode)
    {
        var res = new CommonResponse();
        try
        {
            var result = await _repo.DeleteAsync(caCop, caAcCode);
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

    #region MapToDto
    private static CopAccountDto MapToDto(CopAccount e) => new()
    {
        CaCop = e.CaCop,
        CaAcCode = e.CaAcCode,
    };
    #endregion

    #region MapToEntity
    private static CopAccount MapToEntity(CreateCopAccountDto dto) => new()
    {
        CaCop = dto.CaCop,
        CaAcCode = dto.CaAcCode,
    };
    #endregion
}