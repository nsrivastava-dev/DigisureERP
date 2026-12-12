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
public class SHeadsService
{
    #region Initialization
    private readonly ISHeadsRepository _repo;
    public SHeadsService(ISHeadsRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_SHeadsExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_SHeadsExportRow
        {
            ShCode = x.ShCode,
            ShName = x.ShName,
            ShNature = x.ShNature,
            ShType = x.ShType,
            WorkingDays = x.ShWorkingDays,
            DaysEntry = x.ShDaysEntry,
            ShAcCode = x.ShAcCode,
            ShDcCode = x.ShDcCode,
            ShCcCode = x.ShCcCode,
            EmployeeWise = x.ShEmpWise,
            ShortName = x.ShShortName,
            MultiFactor = x.ShMultiFactor,
            ConsiderForIncomeTax = x.ShConsiderForIncometax,
            DeductionFromEarning = x.ShDeductionFromEarning,
            ExcludeLeave = x.ShExcludeLeave,
            ApplicableDepartment = x.ShApplicableDept,
            ConsiderForOverTime = x.ShConsiderForOverTime,
            HeadType = x.ShHeadType,
            PrintOrder = x.ShPrintOrder,
            BasedOn = x.ShBasedOn,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_SHeadsLookupDto>> GetLookupAsync()
    {
        var sHeads = await _repo.GetAllAsync();

        return sHeads
            .OrderBy(x => x.ShCode)
            .Select(x => new HRMS_SHeadsLookupDto
            {
                id = x.ShCode,
                name = x.ShName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_SHeadsDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_SHeadsDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(HRMS_CreateSHeadsDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new SHeads
        {
                    ShCode = dto.ShCode,
                    ShName = dto.ShName,
                    ShNature = dto.ShNature,
                    ShType = dto.ShType,
                    ShWorkingDays = dto.ShWorkingDays,
                    ShDaysEntry = dto.ShDaysEntry,
                    ShAcCode = dto.ShAcCode,
                    ShDcCode = dto.ShDcCode,
                    ShCcCode = dto.ShCcCode,
                    ShEmpWise = dto.ShEmpWise,
                    ShShortName = dto.ShShortName,
                    ShMultiFactor = dto.ShMultiFactor,
                    ShConsiderForIncometax = dto.ShConsiderForIncometax,
                    ShConsiderForIncomtax = dto.ShConsiderForIncomtax,
                    ShDeductionFromEarning = dto.ShDeductionFromEarning,
                    ShExcludeLeave = dto.ShExcludeLeave,
                    ShApplicableDept = dto.ShApplicableDept,
                    ShConsiderForOverTime = dto.ShConsiderForOverTime,
                    ShHeadType = dto.ShHeadType,
                    ShPrintOrder = dto.ShPrintOrder,
                    ShBasedOn = dto.ShBasedOn,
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
    public async Task<CommonResponse> UpdateAsync(string id, HRMS_UpdateSHeadsDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);        
            if (entity == null)
            {
                throw new InvalidOperationException("SHeads not found.");                    
            }
            entity.ShName = dto.ShName;
            entity.ShNature = dto.ShNature;
            entity.ShType = dto.ShType;
            entity.ShWorkingDays = dto.ShWorkingDays;
            entity.ShDaysEntry = dto.ShDaysEntry;
            entity.ShAcCode = dto.ShAcCode;
            entity.ShDcCode = dto.ShDcCode;
            entity.ShCcCode = dto.ShCcCode;
            entity.ShEmpWise = dto.ShEmpWise;
            entity.ShShortName = dto.ShShortName;
            entity.ShMultiFactor = dto.ShMultiFactor;
            entity.ShConsiderForIncometax = dto.ShConsiderForIncometax;
            entity.ShConsiderForIncomtax = dto.ShConsiderForIncomtax;
            entity.ShDeductionFromEarning = dto.ShDeductionFromEarning;
            entity.ShExcludeLeave = dto.ShExcludeLeave;
            entity.ShApplicableDept = dto.ShApplicableDept;
            entity.ShConsiderForOverTime = dto.ShConsiderForOverTime;
            entity.ShHeadType = dto.ShHeadType;
            entity.ShPrintOrder = dto.ShPrintOrder;
            entity.ShBasedOn = dto.ShBasedOn;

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
    private static HRMS_SHeadsDto MapToDto(SHeads e) => new()
    {
                ShCode = e.ShCode,
                ShName = e.ShName,
                ShNature = e.ShNature,
                ShType = e.ShType,
                ShWorkingDays = e.ShWorkingDays,
                ShDaysEntry = e.ShDaysEntry,
                ShAcCode = e.ShAcCode,
                ShDcCode = e.ShDcCode,
                ShCcCode = e.ShCcCode,
                ShEmpWise = e.ShEmpWise,
                ShShortName = e.ShShortName,
                ShMultiFactor = e.ShMultiFactor,
                ShConsiderForIncometax = e.ShConsiderForIncometax,
                ShConsiderForIncomtax = e.ShConsiderForIncomtax,
                ShDeductionFromEarning = e.ShDeductionFromEarning,
                ShExcludeLeave = e.ShExcludeLeave,
                ShApplicableDept = e.ShApplicableDept,
                ShConsiderForOverTime = e.ShConsiderForOverTime,
                ShHeadType = e.ShHeadType,
                ShPrintOrder = e.ShPrintOrder,
                ShBasedOn = e.ShBasedOn,
    };
    #endregion
}