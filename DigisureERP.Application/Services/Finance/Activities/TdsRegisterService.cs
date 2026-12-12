using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Services.Finance.Activities;

// == TDS Register Transaction (Finance / Activities)
public class TdsRegisterService
{
    private readonly ITdsRegisterRepository _repo;
    public TdsRegisterService(ITdsRegisterRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<TdsRegisterDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetExportDataAsync
    public async Task<List<TdsRegisterExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new TdsRegisterExportRow
        {
            TrDate       = x.TrDate,
            TrSrNo       = x.TrSrNo,
            TrParty      = x.TrParty,
            TrTdsCode    = x.TrTdsCode,
            TrBillAmount = x.TrBillAmount,
            TrTdsAmount  = x.TrTdsAmount,
            TrQuarter    = x.TrQuarter,
        }).ToList();
    }
    #endregion

    #region GetByIdAsync
    public async Task<TdsRegisterDto?> GetByIdAsync(DateTime trDate, int trSrNo)
    {
        var row = await _repo.GetByIdAsync(trDate, trSrNo);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateTdsRegisterDto dto)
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
    public async Task<CommonResponse> UpdateAsync(DateTime trDate, int trSrNo, UpdateTdsRegisterDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(trDate, trSrNo)
                ?? throw new InvalidOperationException("TDS Register entry not found.");

            entity.TrParty              = dto.TrParty;
            entity.TrTdsCode            = dto.TrTdsCode;
            entity.TrTruck              = dto.TrTruck;
            entity.TrGrNo               = dto.TrGrNo;
            entity.TrBillAmount         = dto.TrBillAmount;
            entity.TrTdsAmount          = dto.TrTdsAmount;
            entity.TrVdDataperiod       = dto.TrVdDataperiod;
            entity.TrVdType             = dto.TrVdType;
            entity.TrVdNumber           = dto.TrVdNumber;
            entity.TrVdSrNo             = dto.TrVdSrNo;
            entity.TrChalanNo           = dto.TrChalanNo;
            entity.TrChalanDate         = dto.TrChalanDate;
            entity.TrForm16Print        = dto.TrForm16Print;
            entity.TrReturnPrint        = dto.TrReturnPrint;
            entity.TrDeposited          = dto.TrDeposited;
            entity.TrChalanVDataperiod  = dto.TrChalanVDataperiod;
            entity.TrChalanVType        = dto.TrChalanVType;
            entity.TrChalanVNumber      = dto.TrChalanVNumber;
            entity.TrReturnVdDataperiod = dto.TrReturnVdDataperiod;
            entity.TrReturnVdType       = dto.TrReturnVdType;
            entity.TrReturnVdNumber     = dto.TrReturnVdNumber;
            entity.TrReturnVdSrNo       = dto.TrReturnVdSrNo;
            entity.TrAccount            = dto.TrAccount;
            entity.TrDebitCcDetail      = dto.TrDebitCcDetail;
            entity.TrDebitCcCode        = dto.TrDebitCcCode;
            entity.TrPaymentDate        = dto.TrPaymentDate;
            entity.TrQuarter            = dto.TrQuarter;
            entity.TrAckno              = dto.TrAckno;
            entity.TrCertificateNo      = dto.TrCertificateNo;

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
    public async Task<CommonResponse> DeleteAsync(DateTime trDate, int trSrNo)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(trDate, trSrNo);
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
    private static TdsRegisterDto MapToDto(TdsRegister e) => new()
    {
        TrDate               = e.TrDate,
        TrSrNo               = e.TrSrNo,
        TrParty              = e.TrParty,
        TrTdsCode            = e.TrTdsCode,
        TrTruck              = e.TrTruck,
        TrGrNo               = e.TrGrNo,
        TrBillAmount         = e.TrBillAmount,
        TrTdsAmount          = e.TrTdsAmount,
        TrVdDataperiod       = e.TrVdDataperiod,
        TrVdType             = e.TrVdType,
        TrVdNumber           = e.TrVdNumber,
        TrVdSrNo             = e.TrVdSrNo,
        TrChalanNo           = e.TrChalanNo,
        TrChalanDate         = e.TrChalanDate,
        TrForm16Print        = e.TrForm16Print,
        TrReturnPrint        = e.TrReturnPrint,
        TrDeposited          = e.TrDeposited,
        TrChalanVDataperiod  = e.TrChalanVDataperiod,
        TrChalanVType        = e.TrChalanVType,
        TrChalanVNumber      = e.TrChalanVNumber,
        TrReturnVdDataperiod = e.TrReturnVdDataperiod,
        TrReturnVdType       = e.TrReturnVdType,
        TrReturnVdNumber     = e.TrReturnVdNumber,
        TrReturnVdSrNo       = e.TrReturnVdSrNo,
        TrAccount            = e.TrAccount,
        TrDebitCcDetail      = e.TrDebitCcDetail,
        TrDebitCcCode        = e.TrDebitCcCode,
        TrPaymentDate        = e.TrPaymentDate,
        TrQuarter            = e.TrQuarter,
        TrAckno              = e.TrAckno,
        TrCertificateNo      = e.TrCertificateNo,
    };
    #endregion

    #region MapToEntity
    private static TdsRegister MapToEntity(CreateTdsRegisterDto dto) => new()
    {
        TrDate               = dto.TrDate,
        TrSrNo               = dto.TrSrNo,
        TrParty              = dto.TrParty,
        TrTdsCode            = dto.TrTdsCode,
        TrTruck              = dto.TrTruck,
        TrGrNo               = dto.TrGrNo,
        TrBillAmount         = dto.TrBillAmount,
        TrTdsAmount          = dto.TrTdsAmount,
        TrVdDataperiod       = dto.TrVdDataperiod,
        TrVdType             = dto.TrVdType,
        TrVdNumber           = dto.TrVdNumber,
        TrVdSrNo             = dto.TrVdSrNo,
        TrChalanNo           = dto.TrChalanNo,
        TrChalanDate         = dto.TrChalanDate,
        TrForm16Print        = dto.TrForm16Print,
        TrReturnPrint        = dto.TrReturnPrint,
        TrDeposited          = dto.TrDeposited,
        TrChalanVDataperiod  = dto.TrChalanVDataperiod,
        TrChalanVType        = dto.TrChalanVType,
        TrChalanVNumber      = dto.TrChalanVNumber,
        TrReturnVdDataperiod = dto.TrReturnVdDataperiod,
        TrReturnVdType       = dto.TrReturnVdType,
        TrReturnVdNumber     = dto.TrReturnVdNumber,
        TrReturnVdSrNo       = dto.TrReturnVdSrNo,
        TrAccount            = dto.TrAccount,
        TrDebitCcDetail      = dto.TrDebitCcDetail,
        TrDebitCcCode        = dto.TrDebitCcCode,
        TrPaymentDate        = dto.TrPaymentDate,
        TrQuarter            = dto.TrQuarter,
        TrAckno              = dto.TrAckno,
        TrCertificateNo      = dto.TrCertificateNo,
    };
    #endregion
}
