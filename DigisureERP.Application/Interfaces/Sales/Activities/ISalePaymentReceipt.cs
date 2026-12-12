using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;

//==============================Application@Interfaces========================
//== AUTHOR NAME : GAURAV SHUKLA 
//== CREATE DATE : 13 Oct 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Sales.Activities;

public interface ISalePaymentReceiptRepository
{
    Task<IEnumerable<SalePaymentReceiptListDto>> GetAllAsync(SalePaymentReceiptFilterDto filter);
    Task<SalePaymentReceipt?> GetByIdAsync(short dataPeriod, int number);
    Task<CommonResponse> AddAsync(SalePaymentReceipt entity);
    Task<CommonResponse> UpdateAsync(SalePaymentReceipt entity);
    Task<CommonResponse> DeleteAsync(short dataPeriod, int number);
    Task<SalePaymentReceiptAdviceInfoDto?> GetAdviceInfoAsync(int adviceNumber);

    // MAX(PR_NUMBER) + 1 for given data period
    Task<int> GetNextNumberAsync(short dataPeriod);
    Task<CheckVoucherDetailForPaymentReceipt> CheckVoucherDetailForPaymentReceipt(int VoucherDataPeriod,string VoucherType,int VoucherNumber, int VoucherSerialNumber);
}
