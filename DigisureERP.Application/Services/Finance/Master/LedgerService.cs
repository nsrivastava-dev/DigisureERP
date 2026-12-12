using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;

namespace DigisureERP.Application.Services.Finance.Master;

// == Added By Jaya on 09.07.2026
public class LedgerService
{
    private readonly ILedgerRepository _repo;
    public LedgerService(ILedgerRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<LedgerDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    #endregion

    #region GetExportDataAsync
    public async Task<List<LedgerExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new LedgerExportRow
        {
            LedgerCode = x.LedgerCode,
            LedgerName = x.LedgerName,
            LedgerAcCode = x.LedgerAcCode,
            LedgerDbBsplHead = x.LedgerDbBsplHead,
            LedgerCrBsplHead = x.LedgerCrBsplHead,
        }).ToList();
    }
    #endregion

    #region GetByIdAsync
    public async Task<LedgerDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateLedgerDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new Ledger
            {
                LedgerCode = dto.LedgerCode,
                LedgerName = dto.LedgerName,
                LedgerAcCode = dto.LedgerAcCode,
                LedgerDbBsplHead = dto.LedgerDbBsplHead,
                LedgerCrBsplHead = dto.LedgerCrBsplHead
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
    public async Task<CommonResponse> UpdateAsync(string id, UpdateLedgerDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id)
           ?? throw new InvalidOperationException("Ledger not found.");
            entity.LedgerName = dto.LedgerName;
            entity.LedgerAcCode = dto.LedgerAcCode;
            entity.LedgerDbBsplHead = dto.LedgerDbBsplHead;
            entity.LedgerCrBsplHead = dto.LedgerCrBsplHead;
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
    #endregion

    #region GetAccountsLookupAsync
    // Backs the "GL A/c" dropdown on the Ledger form.
    public async Task<IEnumerable<AccountLookupDto>> GetAccountsLookupAsync()
        => (await _repo.GetAccountsLookupAsync()).Select(a => new AccountLookupDto
        {
            AccountCode = a.AccountCode,
            AccountName = a.AccountName
        });
    #endregion

    #region MapToDto
    private static LedgerDto MapToDto(Ledger e) => new()
    {
        LedgerCode = e.LedgerCode,
        LedgerName = e.LedgerName,
        LedgerAcCode = e.LedgerAcCode,
        LedgerDbBsplHead = e.LedgerDbBsplHead,
        LedgerCrBsplHead = e.LedgerCrBsplHead,
    };
    #endregion

    #region GetLookupAsync
    public async Task<List<LedgerLookupDto>> GetLookupAsync()
        => (await _repo.GetAllAsync())
            .OrderBy(x => x.LedgerCode)
            .Select(x => new LedgerLookupDto { id = x.LedgerCode, name = x.LedgerName })
            .ToList();
    #endregion
}
