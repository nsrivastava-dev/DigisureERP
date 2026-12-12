using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Services.Finance.Activities;

// == Voucher Transaction (Finance / Activities)
public class VoucherService
{
    private readonly IVoucherRepository _repo;
    public VoucherService(IVoucherRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<VoucherDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetExportDataAsync
    public async Task<List<VoucherExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new VoucherExportRow
        {
            DataPeriod = x.DataPeriod,
            Type = x.Type,
            Number = x.Number,
            Date = x.Date,
            Narration = x.Narration,
        }).ToList();
    }
    #endregion

    #region GetByIdAsync
    public async Task<VoucherDto?> GetByIdAsync(short dataPeriod, string type, int number)
    {
        var row = await _repo.GetByIdAsync(dataPeriod, type, number);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateVoucherDto dto)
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
    public async Task<CommonResponse> UpdateAsync(short dataPeriod, string type, int number, UpdateVoucherDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(dataPeriod, type, number)
                ?? throw new InvalidOperationException("Voucher not found.");

            entity.Date = dto.Date;
            entity.Transactions = dto.Transactions;
            entity.Entry = dto.Entry;
            entity.Pass = dto.Pass;
            entity.Post = dto.Post;
            entity.Sanction = dto.Sanction;
            entity.Narration = dto.Narration;
            entity.BhCode = dto.BhCode;
            entity.Encls = dto.Encls;
            entity.RtgsNo = dto.RtgsNo;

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
    public async Task<CommonResponse> DeleteAsync(short dataPeriod, string type, int number)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(dataPeriod, type, number);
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
    private static VoucherDto MapToDto(Voucher e) => new()
    {
        DataPeriod = e.DataPeriod,
        Type = e.Type,
        Number = e.Number,
        Date = e.Date,
        Transactions = e.Transactions,
        Entry = e.Entry,
        Pass = e.Pass,
        Post = e.Post,
        Sanction = e.Sanction,
        Narration = e.Narration,
        BhCode = e.BhCode,
        Encls = e.Encls,
        RtgsNo = e.RtgsNo,
        SalesReceiptNo = e.SalesReceiptNo,
        SalesReceiptDataPeriod = e.SalesReceiptDataPeriod,
    };
    #endregion

    #region MapToEntity
    private static Voucher MapToEntity(CreateVoucherDto dto) => new()
    {
        DataPeriod = dto.DataPeriod,
        Type = dto.Type,
        Number = dto.Number,
        Date = dto.Date,
        Transactions = dto.Transactions,
        Entry = dto.Entry,
        Pass = dto.Pass,
        Post = dto.Post,
        Sanction = dto.Sanction,
        Narration = dto.Narration,
        BhCode = dto.BhCode,
        Encls = dto.Encls,
        RtgsNo = dto.RtgsNo,
    };
    #endregion
}

// == Voucher Detail Transaction (Finance / Activities)
public class VoucherDetailService
{
    private readonly IVoucherDetailRepository _repo;
    public VoucherDetailService(IVoucherDetailRepository repo) => _repo = repo;

    #region GetAllAsync
    public async Task<IEnumerable<VoucherDetailDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetExportDataAsync
    public async Task<List<VoucherDetailExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new VoucherDetailExportRow
        {
            Type = x.Type,
            Number = x.Number,
            SrNo = x.SrNo,
            AcCode = x.AcCode,
            Amount = x.Amount,
            DbCr = x.DbCr,
        }).ToList();
    }
    #endregion

    #region GetByIdAsync
    public async Task<VoucherDetailDto?> GetByIdAsync(short dataPeriod, string type, int number, int srNo)
    {
        var row = await _repo.GetByIdAsync(dataPeriod, type, number, srNo);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync
    public async Task<CommonResponse> CreateAsync(CreateVoucherDetailDto dto)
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
    public async Task<CommonResponse> UpdateAsync(short dataPeriod, string type, int number, int srNo, UpdateVoucherDetailDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = await _repo.GetByIdAsync(dataPeriod, type, number, srNo)
                ?? throw new InvalidOperationException("Voucher Detail not found.");

            entity.AcCode = dto.AcCode;
            entity.Amount = dto.Amount;
            entity.DbCr = dto.DbCr;
            entity.Qty = dto.Qty;
            entity.CcDetail = dto.CcDetail;
            entity.CcCode = dto.CcCode;
            entity.Narr1 = dto.Narr1;
            entity.Narr2 = dto.Narr2;
            entity.ChqName = dto.ChqName;
            entity.RcptNo = dto.RcptNo;
            entity.RcptDate = dto.RcptDate;
            entity.Tag = dto.Tag;
            entity.RefNo = dto.RefNo;
            entity.RefDate = dto.RefDate;
            entity.ChqNo = dto.ChqNo;
            entity.ChqDate = dto.ChqDate;
            entity.BankCode = dto.BankCode;
            entity.BankDate = dto.BankDate;
            entity.BankSerial = dto.BankSerial;
            entity.CtType = dto.CtType;
            entity.CtNumber = dto.CtNumber;
            entity.CtSrNo = dto.CtSrNo;
            entity.Contra = dto.Contra;
            entity.BillVchType = dto.BillVchType;
            entity.BillVchNumber = dto.BillVchNumber;
            entity.BillVchSrno = dto.BillVchSrno;
            entity.PoNo = dto.PoNo;
            entity.PoDate = dto.PoDate;
            entity.BillNo = dto.BillNo;
            entity.BillDate = dto.BillDate;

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
    public async Task<CommonResponse> DeleteAsync(short dataPeriod, string type, int number, int srNo)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _repo.DeleteAsync(dataPeriod, type, number, srNo);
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
    private static VoucherDetailDto MapToDto(VoucherDetail e) => new()
    {
        DataPeriod = e.DataPeriod,
        Type = e.Type,
        Number = e.Number,
        SrNo = e.SrNo,
        AcCode = e.AcCode,
        Amount = e.Amount,
        DbCr = e.DbCr,
        Qty = e.Qty,
        CcDetail = e.CcDetail,
        CcCode = e.CcCode,
        Narr1 = e.Narr1,
        Narr2 = e.Narr2,
        Narr3 = e.Narr3,
        ChqName = e.ChqName,
        RcptNo = e.RcptNo,
        RcptDate = e.RcptDate,
        Tag = e.Tag,
        RefNo = e.RefNo,
        RefDate = e.RefDate,
        ChqNo = e.ChqNo,
        ChqDate = e.ChqDate,
        BankCode = e.BankCode,
        BankDate = e.BankDate,
        BankSerial = e.BankSerial,
        CtType = e.CtType,
        CtNumber = e.CtNumber,
        CtSrNo = e.CtSrNo,
        Contra = e.Contra,
        BillVchType = e.BillVchType,
        BillVchNumber = e.BillVchNumber,
        BillVchSrno = e.BillVchSrno,
        PoNo = e.PoNo,
        PoDate = e.PoDate,
        BillNo = e.BillNo,
        BillDate = e.BillDate,
    };
    #endregion

    #region MapToEntity
    private static VoucherDetail MapToEntity(CreateVoucherDetailDto dto) => new()
    {
        DataPeriod = dto.DataPeriod,
        Type = dto.Type,
        Number = dto.Number,
        SrNo = dto.SrNo,
        AcCode = dto.AcCode,
        Amount = dto.Amount,
        DbCr = dto.DbCr,
        Qty = dto.Qty,
        CcDetail = dto.CcDetail,
        CcCode = dto.CcCode,
        Narr1 = dto.Narr1,
        Narr2 = dto.Narr2,
        ChqName = dto.ChqName,
        RcptNo = dto.RcptNo,
        RcptDate = dto.RcptDate,
        Tag = dto.Tag,
        RefNo = dto.RefNo,
        RefDate = dto.RefDate,
        ChqNo = dto.ChqNo,
        ChqDate = dto.ChqDate,
        BankCode = dto.BankCode,
        BankDate = dto.BankDate,
        BankSerial = dto.BankSerial,
        CtType = dto.CtType,
        CtNumber = dto.CtNumber,
        CtSrNo = dto.CtSrNo,
        Contra = dto.Contra,
        BillVchType = dto.BillVchType,
        BillVchNumber = dto.BillVchNumber,
        BillVchSrno = dto.BillVchSrno,
        PoNo = dto.PoNo,
        PoDate = dto.PoDate,
        BillNo = dto.BillNo,
        BillDate = dto.BillDate,
    };
    #endregion
}