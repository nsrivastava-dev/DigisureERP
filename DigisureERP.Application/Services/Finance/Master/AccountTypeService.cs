using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;

namespace DigisureERP.Application.Services.Finance.Master;

// == Added By Jaya on 09.07.2026
public class AccountTypeService
{
    private readonly IAccountTypeRepository _repo;
    public AccountTypeService(IAccountTypeRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<AccountTypeDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    #endregion

    #region GetExportDataAsync
    public async Task<List<AccountTypeExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new AccountTypeExportRow
        {
            AccountTypeCode = x.AccountTypeCode,
            AccountTypeName = x.AccountTypeName,
        }).ToList();
    }
    #endregion

    #region GetByIdAsync
    public async Task<AccountTypeDto?> GetByIdAsync(short id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateAccountTypeDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new AccountType
            {
                AccountTypeCode = dto.AccountTypeCode,
                AccountTypeName = dto.AccountTypeName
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
    public async Task<CommonResponse> UpdateAsync(short id, UpdateAccountTypeDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id)
           ?? throw new InvalidOperationException("Account Type not found.");
            entity.AccountTypeName = dto.AccountTypeName;
            entity.AccountTypeCode = dto.AccountTypeCode;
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
    private static AccountTypeDto MapToDto(AccountType e) => new()
    {
        AccountTypeCode = e.AccountTypeCode,
        AccountTypeName = e.AccountTypeName,
    };
    #endregion

    #region GetLookupAsync
    public async Task<List<AccountTypeLookupDto>> GetLookupAsync()
        => (await _repo.GetAllAsync())
            .OrderBy(x => x.AccountTypeCode)
            .Select(x => new AccountTypeLookupDto { id = x.AccountTypeCode.ToString(), name = x.AccountTypeName })
            .ToList();
    #endregion
}
