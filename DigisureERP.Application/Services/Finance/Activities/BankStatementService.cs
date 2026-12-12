using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Services.Finance.Activities;

public class BankStatementService
{
    private readonly IBankStatementRepository _repo;
    public BankStatementService(IBankStatementRepository repo) => _repo = repo;

    public async Task<IEnumerable<BankStatementDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    #region GetExportDataAsync
    public async Task<List<BankStatementExportRow>> GetExportDataAsync()
        => (await _repo.GetAllAsync()).Select(x => new BankStatementExportRow
        {
            BsBank = x.BsBank,
            BsDate = x.BsDate,
            BsSrNo = x.BsSrNo,
            BsAmount = x.BsAmount,
            BsDbCr = x.BsDbCr,
            BsChqNo = x.BsChqNo,
            BsDescription = x.BsDescription
        }).ToList();
    #endregion

    #region GetByIdAsync
    public async Task<BankStatementDto?> GetByIdAsync(int bsBank, DateTime bsDate, int bsSrNo)
    {
        var row = await _repo.GetByIdAsync(bsBank, bsDate, bsSrNo);
        return row is null ? null : MapToDto(row);
    }

    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(CreateBankStatementDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new BankStatement
            {
                BsBank = dto.BsBank,
                BsDate = dto.BsDate,
                BsSrNo = dto.BsSrNo,
                BsAmount = dto.BsAmount,
                BsDbCr = dto.BsDbCr,
                BsChqNo = dto.BsChqNo,
                BsTag = dto.BsTag,
                BsIntEntry = dto.BsIntEntry,
                BsDescription = dto.BsDescription,
                BsContra = dto.BsContra,
                BsValueDt = dto.BsValueDt,
                BsContraBank = dto.BsContraBank,
                BsContraDate = dto.BsContraDate,
                BsContraSrNoTiny = dto.BsContraSrNoTiny,
                BsContraSrNo = dto.BsContraSrNo,
                BsIntrest = dto.BsIntrest
            };
            var result = await _repo.AddAsync(entity);
            res.Code = result.Code; 
            res.Success = result.Success; 
            res.Message = result.Message;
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

    public async Task<CommonResponse> UpdateAsync(int bsBank, DateTime bsDate, int bsSrNo, UpdateBankStatementDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(bsBank, bsDate, bsSrNo)
                ?? throw new InvalidOperationException("Bank Statement entry not found.");

            entity.BsAmount = dto.BsAmount;
            entity.BsDbCr = dto.BsDbCr;
            entity.BsChqNo = dto.BsChqNo;
            entity.BsTag = dto.BsTag;
            entity.BsIntEntry = dto.BsIntEntry;
            entity.BsDescription = dto.BsDescription;
            entity.BsContra = dto.BsContra;
            entity.BsValueDt = dto.BsValueDt;
            entity.BsIntrest = dto.BsIntrest;

            var resData = await _repo.UpdateAsync(entity);
            res.Code = resData.Code;
            res.Success = resData.Success;
            res.Message = resData.Message;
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

    #region BulkImportAsync
    public async Task<CommonResponse> BulkImportAsync(BankStatementBulkImportDto dto)
    {
        var res = new CommonResponse();
        try
        {
            res = await _repo.BulkImportAsync(dto.BsBank, dto.FromDate, dto.ToDate, dto.Rows);
        }
        catch (Exception ex) { res.Code = "999"; res.Success = false; res.Message = ex.Message; }
        return res;
    }
    #endregion

    #region Delete Async

    public async Task<CommonResponse> DeleteAsync(int bsBank, DateTime bsDate, int bsSrNo)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(bsBank, bsDate, bsSrNo);
            res.Code = resData.Code;
            res.Success = resData.Success;
            res.Message = resData.Message;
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
    private static BankStatementDto MapToDto(BankStatement e) => new()
    {
        BsBank = e.BsBank,
        BsDate = e.BsDate,
        BsSrNo = e.BsSrNo,
        BsAmount = e.BsAmount,
        BsDbCr = e.BsDbCr,
        BsChqNo = e.BsChqNo,
        BsTag = e.BsTag,
        BsIntEntry = e.BsIntEntry,
        BsDescription = e.BsDescription,
        BsContra = e.BsContra,
        BsValueDt = e.BsValueDt,
        BsContraBank = e.BsContraBank,
        BsContraDate = e.BsContraDate,
        BsContraSrNoTiny = e.BsContraSrNoTiny,
        BsContraSrNo = e.BsContraSrNo,
        BsIntrest = e.BsIntrest
    };
    #endregion
}
