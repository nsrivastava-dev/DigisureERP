using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Application.Interfaces.HRMS.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Services.HRMS.Master;        
public class PrintSalaryHeadsService
{
    #region Initialization
    private readonly IPrintSalaryHeadsRepository _repo;
    public PrintSalaryHeadsService(IPrintSalaryHeadsRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_PrintSalaryHeadsExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_PrintSalaryHeadsExportRow
        {
            SalaryHeadCode = x.PsCode,
            SalaryHeadName = x.PsName,
            ShortName = x.PsShortName,
            AddHeads = x.PsAddHeads,
            SubtractHeads = x.PsSubtractHeads,
            PrintOrder = x.PsPrintOrder,
            PrintStandardValue = x.PsPrintStdValue,
            PrintDaysValue = x.PsPrintDaysValue,
            LineNumber = x.PsLineNumber,
            PrintBlank = x.PsPrintBlank,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_PrintSalaryHeadsLookupDto>> GetLookupAsync()
    {
        var printSalaryHeads = await _repo.GetAllAsync();

        return printSalaryHeads
            .OrderBy(x => x.PsCode)
            .Select(x => new HRMS_PrintSalaryHeadsLookupDto
            {
                id = x.PsCode,
                name = x.PsName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_PrintSalaryHeadsDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_PrintSalaryHeadsDto?> GetByIdAsync(byte id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(HRMS_CreatePrintSalaryHeadsDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new PrintSalaryHeads
        {
                    PsCode = dto.PsCode,
                    PsName = dto.PsName,
                    PsShortName = dto.PsShortName,
                    PsAddHeads = dto.PsAddHeads,
                    PsSubtractHeads = dto.PsSubtractHeads,
                    PsPrintOrder = dto.PsPrintOrder,
                    PsPrintStdValue = dto.PsPrintStdValue,
                    PsPrintDaysValue = dto.PsPrintDaysValue,
                    PsLineNumber = dto.PsLineNumber,
                    PsPrintBlank = dto.PsPrintBlank,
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
    public async Task<CommonResponse> UpdateAsync(byte id, HRMS_UpdatePrintSalaryHeadsDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);      
            if (entity == null)
            {
                throw new InvalidOperationException("PrintSalaryHeads not found.");                    
            }
                    entity.PsName = dto.PsName;
                    entity.PsShortName = dto.PsShortName;
                    entity.PsAddHeads = dto.PsAddHeads;
                    entity.PsSubtractHeads = dto.PsSubtractHeads;
                    entity.PsPrintOrder = dto.PsPrintOrder;
                    entity.PsPrintStdValue = dto.PsPrintStdValue;
                    entity.PsPrintDaysValue = dto.PsPrintDaysValue;
                    entity.PsLineNumber = dto.PsLineNumber;
                    entity.PsPrintBlank = dto.PsPrintBlank;
            var resData = await _repo.UpdateAsync(entity);
            if (resData != null)
            {
                response.Code = resData.Code;
                response.Success = resData.Success;
                response.Message = resData.Message;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(byte id)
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
    private static HRMS_PrintSalaryHeadsDto MapToDto(PrintSalaryHeads e) => new()
    {
                PsCode = e.PsCode,
                PsName = e.PsName,
                PsShortName = e.PsShortName,
                PsAddHeads = e.PsAddHeads,
                PsSubtractHeads = e.PsSubtractHeads,
                PsPrintOrder = e.PsPrintOrder,
                PsPrintStdValue = e.PsPrintStdValue,
                PsPrintDaysValue = e.PsPrintDaysValue,
                PsLineNumber = e.PsLineNumber,
                PsPrintBlank = e.PsPrintBlank,
    };
    #endregion
}