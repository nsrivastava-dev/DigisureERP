using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;

namespace DigisureERP.Application.Services.Finance.Master;

// == Added By Jaya on 08.07.2026 BSPL Heads
public class BsplHeadService
{
    private readonly IBsplHeadRepository _repo;
    public BsplHeadService(IBsplHeadRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<BsplHeadDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetExportDataAsync
    public async Task<List<BsplHeadExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new BsplHeadExportRow
        {
            BsplHeadCode = x.BsplHeadCode,
            BsplHeadName = x.BsplHeadName,
            BsplHeadNature = x.BsplHeadNature?.ToString(),
            BsplHeadParentCode = x.BsplHeadParentCode,
            BsplHeadAmount = x.BsplHeadAmount,
            BsplHeadLastYearAmount = x.BsplHeadLastYearAmount,
            BsplHeadQuantity = x.BsplHeadQuantity,
            BsplHeadLastYearQuantity = x.BsplHeadLastYearQuantity,
        }).ToList();
    }
    #endregion

    #region GetByCodeAsync
    public async Task<BsplHeadDto?> GetByCodeAsync(decimal code)
    {
        var row = await _repo.GetByCodeAsync(code);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateBsplHeadDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new BsplHead
            {
                BsplHeadCode = dto.BsplHeadCode,
                BsplHeadName = dto.BsplHeadName,
                BsplHeadNature = dto.BsplHeadNature,
                BsplHeadExcelRow = dto.BsplHeadExcelRow,
                BsplHeadPrintNumber = dto.BsplHeadPrintNumber,
                BsplHeadParentCode = dto.BsplHeadParentCode,
                BsplHeadAmount = dto.BsplHeadAmount,
                BsplHeadLastYearAmount = dto.BsplHeadLastYearAmount,
                BsplHeadQuantity = dto.BsplHeadQuantity,
                BsplHeadLastYearQuantity = dto.BsplHeadLastYearQuantity,
                BsplHeadIsMain = dto.BsplHeadIsMain,
                BsplHeadIsAdditionalPrint = dto.BsplHeadIsAdditionalPrint,
                BsplHeadIsSchedule = dto.BsplHeadIsSchedule,
                BsplHeadIsVerticalSchedule = dto.BsplHeadIsVerticalSchedule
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
    public async Task<CommonResponse> UpdateAsync(decimal code, UpdateBsplHeadDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByCodeAsync(code)
                ?? throw new InvalidOperationException("BSPL Head not found.");

            entity.BsplHeadName = dto.BsplHeadName;
            entity.BsplHeadNature = dto.BsplHeadNature;
            entity.BsplHeadExcelRow = dto.BsplHeadExcelRow;
            entity.BsplHeadPrintNumber = dto.BsplHeadPrintNumber;
            entity.BsplHeadParentCode = dto.BsplHeadParentCode;
            entity.BsplHeadAmount = dto.BsplHeadAmount;
            entity.BsplHeadLastYearAmount = dto.BsplHeadLastYearAmount;
            entity.BsplHeadQuantity = dto.BsplHeadQuantity;
            entity.BsplHeadLastYearQuantity = dto.BsplHeadLastYearQuantity;
            entity.BsplHeadIsMain = dto.BsplHeadIsMain;
            entity.BsplHeadIsAdditionalPrint = dto.BsplHeadIsAdditionalPrint;
            entity.BsplHeadIsSchedule = dto.BsplHeadIsSchedule;
            entity.BsplHeadIsVerticalSchedule = dto.BsplHeadIsVerticalSchedule;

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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(decimal code)
    {
        try
        {
            var resData = await _repo.DeleteAsync(code);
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
    private static BsplHeadDto MapToDto(BsplHead e) => new()
    {
        BsplHeadCode = e.BsplHeadCode,
        BsplHeadName = e.BsplHeadName,
        BsplHeadNature = e.BsplHeadNature,
        BsplHeadExcelRow = e.BsplHeadExcelRow,
        BsplHeadPrintNumber = e.BsplHeadPrintNumber,
        BsplHeadParentCode = e.BsplHeadParentCode,
        BsplHeadAmount = e.BsplHeadAmount,
        BsplHeadLastYearAmount = e.BsplHeadLastYearAmount,
        BsplHeadQuantity = e.BsplHeadQuantity,
        BsplHeadLastYearQuantity = e.BsplHeadLastYearQuantity,
        BsplHeadIsMain = e.BsplHeadIsMain,
        BsplHeadIsAdditionalPrint = e.BsplHeadIsAdditionalPrint,
        BsplHeadIsSchedule = e.BsplHeadIsSchedule,
        BsplHeadIsVerticalSchedule = e.BsplHeadIsVerticalSchedule
    };
    #endregion

    #region GetLookupAsync
    public async Task<List<BsplHeadLookupDto>> GetLookupAsync()
        => (await _repo.GetAllAsync())
            .OrderBy(x => x.BsplHeadCode)
            .Select(x => new BsplHeadLookupDto { id = x.BsplHeadCode.ToString(), name = x.BsplHeadName })
            .ToList();
    #endregion
}
