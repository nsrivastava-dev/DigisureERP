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
public class LoanTypeService
{
    #region Initialization
    private readonly ILoanTypeRepository _repo;
    public LoanTypeService(ILoanTypeRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_LoanTypeExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_LoanTypeExportRow
        {
            LoanTypeCode = x.LtCode,
            LoanTypeName = x.LtName,
            InterestPercent = x.LtIntPercent,
            LoanType = x.LtType,
            AccountCode = x.LtAcCode,
            SLHEAD = x.LtSlHead,
            DeductionType = x.LtDedType,
            Sequence = x.LtSequence,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_LoanTypeLookupDto>> GetLookupAsync()
    {
        var loanType = await _repo.GetAllAsync();

        return loanType
            .OrderBy(x => x.LtCode)
            .Select(x => new HRMS_LoanTypeLookupDto
            {
                id = x.LtCode,
                name = x.LtName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_LoanTypeDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_LoanTypeDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(HRMS_CreateLoanTypeDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new LoanType
        {
                    LtCode = dto.LtCode,
                    LtName = dto.LtName,
                    LtIntPercent = dto.LtIntPercent,
                    LtType = dto.LtType,
                    LtAcCode = dto.LtAcCode,
                    LtSlHead = dto.LtSlHead,
                    LtDedType = dto.LtDedType,
                    LtSequence = dto.LtSequence,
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
    public async Task<CommonResponse> UpdateAsync(string id, HRMS_UpdateLoanTypeDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);        
            if (entity == null)
            {
                throw new InvalidOperationException("LoanType not found.");                    
            }
                entity.LtName = dto.LtName;
                entity.LtIntPercent = dto.LtIntPercent;
                entity.LtType = dto.LtType;
                entity.LtAcCode = dto.LtAcCode;
                entity.LtSlHead = dto.LtSlHead;
                entity.LtDedType = dto.LtDedType;
                entity.LtSequence = dto.LtSequence;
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
    private static HRMS_LoanTypeDto MapToDto(LoanType e) => new()
    {
                LtCode = e.LtCode,
                LtName = e.LtName,
                LtIntPercent = e.LtIntPercent,
                LtType = e.LtType,
                LtAcCode = e.LtAcCode,
                LtSlHead = e.LtSlHead,
                LtDedType = e.LtDedType,
                LtSequence = e.LtSequence,
    };
    #endregion
}