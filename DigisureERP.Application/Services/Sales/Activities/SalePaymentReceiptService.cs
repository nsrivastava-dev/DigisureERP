using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;

//==============================Application@Services==========================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 13 Oct 2026
//============================================================================
namespace DigisureERP.Application.Services.Sales.Activities;

public class SalePaymentReceiptService
{
    #region Initialization

    private readonly ISalePaymentReceiptRepository _repo;

    public SalePaymentReceiptService(ISalePaymentReceiptRepository repo) => _repo = repo;

    #endregion


    #region GetAllAsync

    public async Task<IEnumerable<SalePaymentReceiptListDto>> GetAllAsync(
        SalePaymentReceiptFilterDto filter)
        => await _repo.GetAllAsync(filter ?? new SalePaymentReceiptFilterDto());

    #endregion


    #region GetByIdAsync

    public async Task<SalePaymentReceiptDto?> GetByIdAsync(short dataPeriod, int number)
    {
        var row = await _repo.GetByIdAsync(dataPeriod, number);
        return row is null ? null : MapToDto(row);
    }

    #endregion

    #region GetAdviceInfoAsync

    public async Task<SalePaymentReceiptAdviceInfoDto?> GetAdviceInfoAsync(int adviceNumber)
        => await _repo.GetAdviceInfoAsync(adviceNumber);

    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(SalePaymentReceiptCreateDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var details = MapDetails(dto.DataPeriod, 0, dto.Details);

            var entity = new SalePaymentReceipt
            {
                DataPeriod = dto.DataPeriod,
                PaymentReceiptNumber = dto.PaymentReceiptNumber,
                PaymentReceiptDate = dto.PaymentReceiptDate,
                PartyCode = dto.PartyCode,
                ProductCode = dto.ProductCode,
                SaleAdviceNumber = dto.SaleAdviceNumber,
              //  SaleAdviceDataPeriod = dto.SaleAdviceDataPeriod ?? dto.DataPeriod,
                SaleAdviceDataPeriod = dto.SaleAdviceDataPeriod,
                PoNumber = dto.PoNumber,
                PoDate = dto.PoDate,
                CashAmount = dto.CashAmount,
                ExtraAmount = dto.ExtraAmount,
                AgentAmount = dto.AgentAmount,
                TdsAmount = dto.TdsAmount,
                CloserAmount = dto.CloserAmount,
                LoanAmount = dto.LoanAmount,
                LoanDate = dto.LoanDate,
                BankCode = dto.BankCode,
                DepositBankCode = dto.DepositBankCode,
                DepositDate = dto.DepositDate,
                VoucherDataPeriod = dto.VoucherDataPeriod,
                VoucherType = dto.VoucherType,
                VoucherNumber = dto.VoucherNumber,
                VoucherSerialNumber = dto.VoucherSerialNumber,

                TotalAmount = CalculateTotal(dto.CashAmount, details),

                Details = details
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

    public async Task<CommonResponse> UpdateAsync(
        short dataPeriod,
        int number,
        SalePaymentReceiptUpdateDto dto)
    {
        var response = new CommonResponse();

        try
        {
            var entity = await _repo.GetByIdAsync(dataPeriod, number);

            if (entity == null)
            {
                throw new InvalidOperationException("Payment Receipt not found.");
            }

            var details = MapDetails(dataPeriod, number, dto.Details);

            entity.PaymentReceiptDate = dto.PaymentReceiptDate;
            entity.PartyCode = dto.PartyCode;
            entity.ProductCode = dto.ProductCode;
            entity.SaleAdviceNumber = dto.SaleAdviceNumber;
            //entity.SaleAdviceDataPeriod = dto.SaleAdviceDataPeriod ?? dataPeriod;
            entity.SaleAdviceDataPeriod = dto.SaleAdviceDataPeriod;
            entity.PoNumber = dto.PoNumber;
            entity.PoDate = dto.PoDate;
            entity.CashAmount = dto.CashAmount;
            entity.ExtraAmount = dto.ExtraAmount;
            entity.AgentAmount = dto.AgentAmount;
            entity.TdsAmount = dto.TdsAmount;
            entity.CloserAmount = dto.CloserAmount;
            entity.LoanAmount = dto.LoanAmount;
            entity.LoanDate = dto.LoanDate;
            entity.BankCode = dto.BankCode;
            entity.DepositBankCode = dto.DepositBankCode;
            entity.DepositDate = dto.DepositDate;

            entity.TotalAmount = CalculateTotal(dto.CashAmount, details);

            entity.Details = details;

            var resData = await _repo.UpdateAsync(entity);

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

    #region DeleteAsync

    public async Task<CommonResponse> DeleteAsync(short dataPeriod, int number)
    {
        var res = new CommonResponse();

        try
        {
            var resData = await _repo.DeleteAsync(dataPeriod, number);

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

    #region GetNextNumberAsync

    public async Task<int> GetNextNumberAsync(short dataPeriod)
    {
        try
        {
            var res = await _repo.GetNextNumberAsync(dataPeriod);
            return res;
        }
        catch(Exception e)
        {
            return 0;
        }
       
    }
      

    #endregion

    #region Helpers

    private static List<SalePaymentReceiptDetail> MapDetails(
        short dataPeriod,
        int number,
        IEnumerable<SalePaymentReceiptDetailDto>? details)
    {
        var list = (details ?? Enumerable.Empty<SalePaymentReceiptDetailDto>()).ToList();

        if (list.Count > byte.MaxValue)
        {
            throw new InvalidOperationException("Maximum 255 draft rows allowed.");
        }

        return list.Select((detail, index) => new SalePaymentReceiptDetail
        {
            DataPeriod = dataPeriod,
            PaymentReceiptNumber = number,
            SerialNumber = detail.SerialNumber,
            BankCode = detail.BankCode,
            PayNumber = detail.PayNumber,
            PayDate = detail.PayDate,
            Amount = detail.Amount,
            //CbsNumber = detail.CbsNumber,
           // CbsDataPeriod = detail.CbsDataPeriod,
            VoucherDataPeriod = detail.VoucherDataPeriod,
            VoucherType = detail.VoucherType,
            VoucherNumber = detail.VoucherNumber,
            VoucherSerialNumber = detail.VoucherSerialNumber,
        }).ToList();
    }
    private static decimal CalculateTotal(
        decimal? cashAmount,
        IEnumerable<SalePaymentReceiptDetail> details)
        => Math.Round((cashAmount ?? 0m) + details.Sum(d => d.Amount ?? 0m), 2);

    #endregion

    #region MapToDto

    private static SalePaymentReceiptDto MapToDto(SalePaymentReceipt e) => new()
    {
        DataPeriod = e.DataPeriod,
        PaymentReceiptNumber = e.PaymentReceiptNumber,
        PaymentReceiptDate = e.PaymentReceiptDate,
        PartyCode = e.PartyCode,
        //ProductCode = e.ProductCode,
        //SaleAdviceNumber = e.SaleAdviceNumber,
        //SaleAdviceDataPeriod = e.SaleAdviceDataPeriod,
        //PoNumber = e.PoNumber,
        //PoDate = e.PoDate,
        TotalAmount = e.TotalAmount,
        CashAmount = e.CashAmount,
        ExtraAmount = e.ExtraAmount,
        AgentAmount = e.AgentAmount,
        TdsAmount = e.TdsAmount,
        CloserAmount = e.CloserAmount,
        LoanAmount = e.LoanAmount,
        LoanDate = e.LoanDate,
        BankCode = e.BankCode,
        DepositBankCode = e.DepositBankCode,
        DepositDate = e.DepositDate,
        

        Details = e.Details?.Select(detail => new SalePaymentReceiptDetailDto
        {
            SerialNumber = detail.SerialNumber,
            BankCode = detail.BankCode,
            PayNumber = detail.PayNumber,
            PayDate = detail.PayDate,
            Amount = detail.Amount,
            //CbsNumber = detail.CbsNumber,
            //CbsDataPeriod = detail.CbsDataPeriod,
            VoucherDataPeriod = detail.VoucherDataPeriod,
            VoucherType = detail.VoucherType,
            VoucherNumber = detail.VoucherNumber,
            VoucherSerialNumber = detail.VoucherSerialNumber,
        }).ToList() ?? new List<SalePaymentReceiptDetailDto>()
    };

    #endregion

    //#region GetAdviceInfoAsync

    //public async Task<SalePaymentReceiptAdviceInfoDto?> GetAdviceInfoAsync(int adviceNumber)
    //    => await _repo.GetAdviceInfoAsync(adviceNumber);

    //#endregion

    #region  CheckVoucherDetailForPaymentReceipt
    public async Task<CheckVoucherDetailForPaymentReceipt?> CheckVoucherDetailForPaymentReceipt(int VoucherDataPeriod, string VoucherType, int VoucherNumber, int VoucherSerialNumber)
    {
        var res = new CheckVoucherDetailForPaymentReceipt();
        var row = await _repo.CheckVoucherDetailForPaymentReceipt(VoucherDataPeriod, VoucherType, VoucherNumber, VoucherSerialNumber);
       if (row != null)
        {
            res = row;
        }
        return res;
    }
    #endregion
}
