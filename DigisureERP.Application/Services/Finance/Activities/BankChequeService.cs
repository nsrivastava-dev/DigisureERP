using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Services.Finance.Activities;

public class BankChequeService
{
    private readonly IBankChequeRepository _repo;
    public BankChequeService(IBankChequeRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<BankChequeDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetExportDataAsync
    public async Task<List<BankChequeExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new BankChequeExportRow
        {
            BcBank = x.BcBank,
            BcCheque = x.BcCheque,
            BcPrinted = x.BcPrinted,
        }).ToList();
    }
    #endregion

    #region GetByIdAsync
    public async Task<BankChequeDto?> GetByIdAsync(int bcBank, string bcCheque)
    {
        var row = await _repo.GetByIdAsync(bcBank, bcCheque);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateBankChequeDto dto)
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
    public async Task<CommonResponse> UpdateAsync(int bcBank, string bcCheque, UpdateBankChequeDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _repo.UpdateAsync(bcBank, bcCheque, dto.BcPrinted);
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
    public async Task<CommonResponse> DeleteAsync(int bcBank, string bcCheque)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(bcBank, bcCheque);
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

    #region MapToDto
    private static BankChequeDto MapToDto(BankCheque e) => new()
    {
        BcBank = e.BcBank,
        BcCheque = e.BcCheque,
        BcPrinted = e.BcPrinted,
    };
    #endregion

    #region MapToEntity
    private static BankCheque MapToEntity(CreateBankChequeDto dto) => new()
    {
        BcBank = dto.BcBank,
        BcCheque = dto.BcCheque,
        BcPrinted = dto.BcPrinted,
    };
    #endregion
}