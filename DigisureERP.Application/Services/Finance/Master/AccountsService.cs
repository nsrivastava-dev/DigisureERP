using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;


//==============================Application@Services==========================
//== AUTHOR NAME :Jaya Srivastava
//== CREATE DATE : 09 Jul 2026
//============================================================================
namespace DigisureERP.Application.Services.Finance.Master;        
public class AccountsService
{
    #region Initialization
    private readonly IAccountsRepository _repo;
    public AccountsService(IAccountsRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<Finance_AccountsExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new Finance_AccountsExportRow
        {
            ACode = x.ACode,
            AName = x.AName,
            ALedger = x.ALedger,
            ACopCode = x.ACopCode?.ToString(),
            ACopRate = x.ACopRate?.ToString(),
            AOpBal = x.AOpBal?.ToString(),
            ADbCr = x.ADbCr?.ToString(),
            AQuantity = x.AQuantity?.ToString(),
            AOpQty = x.AOpQty?.ToString(),
            AType = x.AType?.ToString(),
            AProvCode = x.AProvCode,
            ADbBsplHead = x.ADbBsplHead?.ToString(),
            ACrBsplHead = x.ACrBsplHead?.ToString(),
            AAutoRef = x.AAutoRef?.ToString(),
            AAlias = x.AAlias,
            ALock = x.ALock?.ToString(),
            AClubbedLedger = x.AClubbedLedger?.ToString(),
            ACrDate = x.ACrDate?.ToString(),
            AOldCode = x.AOldCode,
            ALastClos = x.ALastClos?.ToString(),
            ALastDbCr = x.ALastDbCr?.ToString(),
            ALastClosQty = x.ALastClosQty?.ToString(),
            ALastDbBsplHead = x.ALastDbBsplHead?.ToString(),
            ALastCrBsplHead = x.ALastCrBsplHead?.ToString(),
            AClosingBal = x.AClosingBal?.ToString(),
            ATrialSerial = x.ATrialSerial,
            SOldCode = x.SOldCode,
            ACcMandatory = x.ACcMandatory?.ToString(),
            AAcGroup = x.AAcGroup,
            ADontTakeCc = x.ADontTakeCc?.ToString(),
            AUCode = x.AUCode,
            ADateTime = x.ADateTime?.ToString(),
            ATagOpening = x.ATagOpening?.ToString(),
            ASheetname = x.ASheetname,
            ADrCellname = x.ADrCellname,
            ACrCellname = x.ACrCellname,
            APrintQty = x.APrintQty?.ToString(),
            ANature = x.ANature?.ToString(),
            ARcmApplicable = x.ARcmApplicable?.ToString(),
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<Finance_AccountsLookupDto>> GetLookupAsync()
    {
        var _Accounts = await _repo.GetAllAsync();

        return _Accounts
            .OrderBy(x => x.ACode)
            .Select(x => new Finance_AccountsLookupDto
            {
                id = x.ACode,
                name = x.AName
            })
            .ToList();
    }
    #endregion

    #region GetAccountGroupLookupAsync
    public async Task<List<Finance_AccountGroupLookupDto>> GetAccountGroupLookupAsync()
        => (await _repo.GetAccountGroupLookupAsync()).ToList();
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<Finance_AccountsDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<Finance_AccountsDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Finance_CreateAccountsDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new Accounts
            {
                        ACode = dto.ACode,
                        AName = dto.AName,
                        ALedger = dto.ALedger,
                        ACopCode = dto.ACopCode,
                        ACopRate = dto.ACopRate,
                        AOpBal = dto.AOpBal,
                        ADbCr = dto.ADbCr,
                        AQuantity = dto.AQuantity,
                        AOpQty = dto.AOpQty,
                        AType = dto.AType,
                        AProvCode = dto.AProvCode,
                        ADbBsplHead = dto.ADbBsplHead,
                        ACrBsplHead = dto.ACrBsplHead,
                        AAutoRef = dto.AAutoRef,
                        AAlias = dto.AAlias,
                        ALock = dto.ALock,
                        AClubbedLedger = dto.AClubbedLedger,
                        ACrDate = dto.ACrDate,
                        AOldCode = dto.AOldCode,
                        ALastClos = dto.ALastClos,
                        ALastDbCr = dto.ALastDbCr,
                        ALastClosQty = dto.ALastClosQty,
                        ALastDbBsplHead = dto.ALastDbBsplHead,
                        ALastCrBsplHead = dto.ALastCrBsplHead,
                        AClosingBal = dto.AClosingBal,
                        ATrialSerial = dto.ATrialSerial,
                        SOldCode = dto.SOldCode,
                        ACcMandatory = dto.ACcMandatory,
                        AAcGroup = dto.AAcGroup,
                        ADontTakeCc = dto.ADontTakeCc,
                        AUCode = dto.AUCode,
                        ADateTime = dto.ADateTime,
                        ATagOpening = dto.ATagOpening,
                        ASheetname = dto.ASheetname,
                        ADrCellname = dto.ADrCellname,
                        ACrCellname = dto.ACrCellname,
                        APrintQty = dto.APrintQty,
                        ANature = dto.ANature,
                        ARcmApplicable = dto.ARcmApplicable,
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
    public async Task<CommonResponse> UpdateAsync(string id, Finance_UpdateAccountsDto dto)
    {
        var response = new CommonResponse();
        try
        {                    
            var entity = await _repo.GetByIdAsync(id);
            
            if (entity == null)
            {
                throw new InvalidOperationException("Accounts not found.");                    
            }
                    // NOTE: entity.AName is intentionally NOT assigned here —
                    // the stored procedure hard-rejects any name change with
                    // "ACCOUNTS NAME UPDATION NOT ALLOWED CALL ADMINISTRATOR".
                    // Name is immutable after creation, same as ACode.
                    entity.AAlias = dto.AAlias;
                    entity.ALedger = dto.ALedger;
                    entity.ADbBsplHead = dto.ADbBsplHead;
                    entity.ACrBsplHead = dto.ACrBsplHead;
                    entity.ACopCode = dto.ACopCode;
                    entity.ACopRate = dto.ACopRate;
                    entity.AOpBal = dto.AOpBal;
                    entity.ADbCr = dto.ADbCr;
                    entity.AQuantity = dto.AQuantity;
                    entity.AOpQty = dto.AOpQty;
                    entity.ARcmApplicable = dto.ARcmApplicable;
                    entity.AType = dto.AType;
                    entity.AProvCode = dto.AProvCode;
                    entity.AClosingBal = dto.AClosingBal;
                    entity.ALock = dto.ALock;
                    entity.AClubbedLedger = dto.AClubbedLedger;
                    entity.ADontTakeCc = dto.ADontTakeCc;
                    entity.ACcMandatory = dto.ACcMandatory;
                    entity.AUCode = dto.AUCode;
                    entity.ANature = dto.ANature;
                    // NOTE: AAutoRef, ACrDate, AOldCode, ALastClos, ALastDbCr,
                    // ALastClosQty, ALastDbBsplHead, ALastCrBsplHead, ATrialSerial,
                    // SOldCode, AAcGroup, ADateTime, ATagOpening, ASheetname,
                    // ADrCellname, ACrCellname, APrintQty are intentionally NOT
                    // assigned here. They don't appear on the Accounts form (per
                    // the original ERP screen + Excel spec), so whatever value
                    // already exists on the row is left untouched rather than
                    // being overwritten with whatever the (field-less) DTO
                    // happens to default to.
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

    #region GetInvalidLedgerAccountsAsync
    public async Task<List<Finance_InvalidLedgerAccountDto>> GetInvalidLedgerAccountsAsync()
        => (await _repo.GetInvalidLedgerAccountsAsync()).ToList();
    #endregion

    #region FixInvalidLedgerAccountsAsync
    public async Task<Finance_FixInvalidLedgerResultDto> FixInvalidLedgerAccountsAsync()
        => await _repo.FixInvalidLedgerAccountsAsync();
    #endregion

    #region MapToDto
    private static Finance_AccountsDto MapToDto(Accounts e) => new()
    {
                ACode = e.ACode,
                AName = e.AName,
                ALedger = e.ALedger,
                ACopCode = e.ACopCode,
                ACopRate = e.ACopRate,
                AOpBal = e.AOpBal,
                ADbCr = e.ADbCr,
                AQuantity = e.AQuantity,
                AOpQty = e.AOpQty,
                AType = e.AType,
                AProvCode = e.AProvCode,
                ADbBsplHead = e.ADbBsplHead,
                ACrBsplHead = e.ACrBsplHead,
                AAutoRef = e.AAutoRef,
                AAlias = e.AAlias,
                ALock = e.ALock,
                AClubbedLedger = e.AClubbedLedger,
                ACrDate = e.ACrDate,
                AOldCode = e.AOldCode,
                ALastClos = e.ALastClos,
                ALastDbCr = e.ALastDbCr,
                ALastClosQty = e.ALastClosQty,
                ALastDbBsplHead = e.ALastDbBsplHead,
                ALastCrBsplHead = e.ALastCrBsplHead,
                AClosingBal = e.AClosingBal,
                ATrialSerial = e.ATrialSerial,
                SOldCode = e.SOldCode,
                ACcMandatory = e.ACcMandatory,
                AAcGroup = e.AAcGroup,
                ADontTakeCc = e.ADontTakeCc,
                AUCode = e.AUCode,
                ADateTime = e.ADateTime,
                ATagOpening = e.ATagOpening,
                ASheetname = e.ASheetname,
                ADrCellname = e.ADrCellname,
                ACrCellname = e.ACrCellname,
                APrintQty = e.APrintQty,
                ANature = e.ANature,
                ARcmApplicable = e.ARcmApplicable,
    };
    #endregion
}