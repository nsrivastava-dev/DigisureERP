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
public class BankService_HRMS
{
    #region Initialization
    private readonly IBankRepository_HRMS _repo;
    public BankService_HRMS(IBankRepository_HRMS repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_BankExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_BankExportRow
        {
            BankCode = x.BCode.ToString(),
            BankName = x.BName,
            AddressLine1 = x.BAddressLine1,
            AddressLine2 = x.BAddressLine2,
            AccountNumber = x.BAccountNo,
            BranchCode = x.BBranchCode,
            ReferenceCode = x.BRefCode,
            Description = x.BDescription,
            PayIdentifier = x.BPayIdentifier,
            DebitAccountNumber = x.BDebitAcNo,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_BankLookupDto>> GetLookupAsync()
    {
        var bank = await _repo.GetAllAsync();

        return bank
            .OrderBy(x => x.BCode)
            .Select(x => new HRMS_BankLookupDto
            {
                id = x.BCode,
                name = x.BName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_BankDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_BankDto?> GetByIdAsync(short id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(HRMS_CreateBankDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Bank_HRMS
            {
                BCode = dto.BCode,
                BName = dto.BName,
                BAddressLine1 = dto.BAddressLine1,
                BAddressLine2 = dto.BAddressLine2,
                BAccountNo = dto.BAccountNo,
                BBranchCode = dto.BBranchCode,
                BRefCode = dto.BRefCode,
                BDescription = dto.BDescription,
                BPayIdentifier = dto.BPayIdentifier,
                BDebitAcNo = dto.BDebitAcNo,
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
    public async Task<CommonResponse> UpdateAsync(short id, HRMS_UpdateBankDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity == null)
            {
                throw new InvalidOperationException("Bank not found.");
            }
            entity.BName = dto.BName;
            entity.BAddressLine1 = dto.BAddressLine1;
            entity.BAddressLine2 = dto.BAddressLine2;
            entity.BAccountNo = dto.BAccountNo;
            entity.BBranchCode = dto.BBranchCode;
            entity.BRefCode = dto.BRefCode;
            entity.BDescription = dto.BDescription;
            entity.BPayIdentifier = dto.BPayIdentifier;
            entity.BDebitAcNo = dto.BDebitAcNo;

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
    private static HRMS_BankDto MapToDto(Bank_HRMS e) => new()
    {
        BCode = e.BCode,
        BName = e.BName,
        BAddressLine1 = e.BAddressLine1,
        BAddressLine2 = e.BAddressLine2,
        BAccountNo = e.BAccountNo,
        BBranchCode = e.BBranchCode,
        BRefCode = e.BRefCode,
        BDescription = e.BDescription,
        BPayIdentifier = e.BPayIdentifier,
        BDebitAcNo = e.BDebitAcNo,
    };
    #endregion
}