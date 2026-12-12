using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Application.Services.Finance.Master;        
public class BankService_Finance
{
    #region Initialization
    private readonly IBankRepository_Finance _repo;
    public BankService_Finance(IBankRepository_Finance repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<Finance_BankExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new Finance_BankExportRow
        {
            BCode = x.BCode,
            BName = x.BName,
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<Finance_BankLookupDto>> GetLookupAsync()
    {
        var _Bank = await _repo.GetAllAsync();

        return _Bank
            .OrderBy(x => x.BCode)
            .Select(x => new Finance_BankLookupDto
            {
                id = x.BCode,
                name = x.BName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    //public async Task<IEnumerable<Finance_BankDto>> GetAllAsync()
    //    =>  (await _repo.GetAllAsync()).Select(MapToDto);
    public async Task<IEnumerable<Finance_BankDto>> GetAllAsync()
    {
        try
        {
            var data = await _repo.GetAllAsync();

            return data.Select(MapToDto);
        }
        catch (Exception ex)
        {
            throw new Exception("Error while fetching Bank data.", ex);
        }
    }
    #endregion

    #region GetByIdAsync
    public async Task<Finance_BankDto?> GetByIdAsync(int id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(Finance_CreateBankDto dto)
    {
        var response = new CommonResponse();
        try
        {
            var entity = new BankFinance
            {
                        BCode = dto.BCode,
                        BName = dto.BName,
                        BAcCode = dto.BAcCode,
                        BSalesBankCode = dto.BSalesBankCode,
                        BCcAccount = dto.BCcAccount,
                        BCcLimit = dto.BCcLimit,
                        BLock = dto.BLock,
                        BOpBal = dto.BOpBal,
                        BDbCr = dto.BDbCr,
                        BChequeNameTop = dto.BChequeNameTop,
                        BChequeNameLeft = dto.BChequeNameLeft,
                        BChequeNameLength = dto.BChequeNameLength,
                        BChequeDateTop = dto.BChequeDateTop,
                        BChequeDateLeft = dto.BChequeDateLeft,
                        BChequeDateLength = dto.BChequeDateLength,
                        BChequeAmtTop = dto.BChequeAmtTop,
                        BChequeAmtLeft = dto.BChequeAmtLeft,
                        BChequeAmtLength = dto.BChequeAmtLength,
                        BChequeAmtWordsTop = dto.BChequeAmtWordsTop,
                        BChequeAmtWordsLeft = dto.BChequeAmtWordsLeft,
                        BChequeAmtWordsLength = dto.BChequeAmtWordsLength,
                        BAcpayeeTop = dto.BAcpayeeTop,
                        BAcpayeeLeft = dto.BAcpayeeLeft,
                        BAcPayeeLeft2 = dto.BAcPayeeLeft2,
                        BAcCodeTop = dto.BAcCodeTop,
                        BAcCodeLeft = dto.BAcCodeLeft,
                        BAcCodeLen = dto.BAcCodeLen,
                        BFtr1Top = dto.BFtr1Top,
                        BFtr1Left = dto.BFtr1Left,
                        BFtr1Len = dto.BFtr1Len,
                        BFtr2Top = dto.BFtr2Top,
                        BFtr2Left = dto.BFtr2Left,
                        BFtr2Len = dto.BFtr2Len,
                        BFtr3Top = dto.BFtr3Top,
                        BFtr3Left = dto.BFtr3Left,
                        BFtr3Len = dto.BFtr3Len,
                        BAcnumber = dto.BAcnumber,
                        BRtgsDebitAcCode = dto.BRtgsDebitAcCode,
                        BAddress1 = dto.BAddress1,
                        BAddress2 = dto.BAddress2,
                        BAddress3 = dto.BAddress3,
                        BChqdateGap = dto.BChqdateGap,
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
    public async Task<CommonResponse> UpdateAsync(int id, Finance_UpdateBankDto dto)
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
                    entity.BAcCode = dto.BAcCode;
                    entity.BSalesBankCode = dto.BSalesBankCode;
                    entity.BCcAccount = dto.BCcAccount;
                    entity.BCcLimit = dto.BCcLimit;
                    entity.BLock = dto.BLock;
                    entity.BOpBal = dto.BOpBal;
                    entity.BDbCr = dto.BDbCr;
                    entity.BChequeNameTop = dto.BChequeNameTop;
                    entity.BChequeNameLeft = dto.BChequeNameLeft;
                    entity.BChequeNameLength = dto.BChequeNameLength;
                    entity.BChequeDateTop = dto.BChequeDateTop;
                    entity.BChequeDateLeft = dto.BChequeDateLeft;
                    entity.BChequeDateLength = dto.BChequeDateLength;
                    entity.BChequeAmtTop = dto.BChequeAmtTop;
                    entity.BChequeAmtLeft = dto.BChequeAmtLeft;
                    entity.BChequeAmtLength = dto.BChequeAmtLength;
                    entity.BChequeAmtWordsTop = dto.BChequeAmtWordsTop;
                    entity.BChequeAmtWordsLeft = dto.BChequeAmtWordsLeft;
                    entity.BChequeAmtWordsLength = dto.BChequeAmtWordsLength;
                    entity.BAcpayeeTop = dto.BAcpayeeTop;
                    entity.BAcpayeeLeft = dto.BAcpayeeLeft;
                    entity.BAcPayeeLeft2 = dto.BAcPayeeLeft2;
                    entity.BAcCodeTop = dto.BAcCodeTop;
                    entity.BAcCodeLeft = dto.BAcCodeLeft;
                    entity.BAcCodeLen = dto.BAcCodeLen;
                    entity.BFtr1Top = dto.BFtr1Top;
                    entity.BFtr1Left = dto.BFtr1Left;
                    entity.BFtr1Len = dto.BFtr1Len;
                    entity.BFtr2Top = dto.BFtr2Top;
                    entity.BFtr2Left = dto.BFtr2Left;
                    entity.BFtr2Len = dto.BFtr2Len;
                    entity.BFtr3Top = dto.BFtr3Top;
                    entity.BFtr3Left = dto.BFtr3Left;
                    entity.BFtr3Len = dto.BFtr3Len;
                    entity.BAcnumber = dto.BAcnumber;
                    entity.BRtgsDebitAcCode = dto.BRtgsDebitAcCode;
                    entity.BAddress1 = dto.BAddress1;
                    entity.BAddress2 = dto.BAddress2;
                    entity.BAddress3 = dto.BAddress3;
                    entity.BChqdateGap = dto.BChqdateGap;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id)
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
    private static Finance_BankDto MapToDto(BankFinance e) => new()
    {
        BCode = e.BCode,
        BName = e.BName,
        BAcCode = e.BAcCode,
        BSalesBankCode = e.BSalesBankCode,
        BCcAccount = e.BCcAccount,
        BCcLimit = e.BCcLimit,
        BLock = e.BLock,
        BOpBal = e.BOpBal,
        BDbCr = e.BDbCr,
        BChequeNameTop = e.BChequeNameTop,
        BChequeNameLeft = e.BChequeNameLeft,
        BChequeNameLength = e.BChequeNameLength,
        BChequeDateTop = e.BChequeDateTop,
        BChequeDateLeft = e.BChequeDateLeft,
        BChequeDateLength = e.BChequeDateLength,
        BChequeAmtTop = e.BChequeAmtTop,
        BChequeAmtLeft = e.BChequeAmtLeft,
        BChequeAmtLength = e.BChequeAmtLength,
        BChequeAmtWordsTop = e.BChequeAmtWordsTop,
        BChequeAmtWordsLeft = e.BChequeAmtWordsLeft,
        BChequeAmtWordsLength = e.BChequeAmtWordsLength,
        BAcpayeeTop = e.BAcpayeeTop,
        BAcpayeeLeft = e.BAcpayeeLeft,
        BAcPayeeLeft2 = e.BAcPayeeLeft2,
        BAcCodeTop = e.BAcCodeTop,
        BAcCodeLeft = e.BAcCodeLeft,
        BAcCodeLen = e.BAcCodeLen,
        BFtr1Top = e.BFtr1Top,
        BFtr1Left = e.BFtr1Left,
        BFtr1Len = e.BFtr1Len,
        BFtr2Top = e.BFtr2Top,
        BFtr2Left = e.BFtr2Left,
        BFtr2Len = e.BFtr2Len,
        BFtr3Top = e.BFtr3Top,
        BFtr3Left = e.BFtr3Left,
        BFtr3Len = e.BFtr3Len,
        BAcnumber = e.BAcnumber,
        BRtgsDebitAcCode = e.BRtgsDebitAcCode,
        BAddress1 = e.BAddress1,
        BAddress2 = e.BAddress2,
        BAddress3 = e.BAddress3,
        BChqdateGap = e.BChqdateGap,
    };
    #endregion
}