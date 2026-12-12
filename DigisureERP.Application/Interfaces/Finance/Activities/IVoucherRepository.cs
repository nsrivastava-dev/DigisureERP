using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Interfaces.Finance.Activities;

public interface IVoucherRepository
{
    Task<IEnumerable<Voucher>> GetAllAsync();
    Task<Voucher?> GetByIdAsync(short dataPeriod, string type, int number);
    Task<CommonResponse> AddAsync(Voucher entity);
    Task<CommonResponse> UpdateAsync(Voucher entity);
    Task<CommonResponse> DeleteAsync(short dataPeriod, string type, int number);
}

public interface IVoucherDetailRepository
{
    Task<IEnumerable<VoucherDetail>> GetAllAsync();
    Task<VoucherDetail?> GetByIdAsync(short dataPeriod, string type, int number, int srNo);
    Task<CommonResponse> AddAsync(VoucherDetail entity);
    Task<CommonResponse> UpdateAsync(VoucherDetail entity);
    Task<CommonResponse> DeleteAsync(short dataPeriod, string type, int number, int srNo);
}
