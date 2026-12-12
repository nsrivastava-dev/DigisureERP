using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;

//==============================Application@Interfaces========================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 16 Oct 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Sales.Activities;

public interface ISugarLoadingSlipEntryRepository
{
    // Filter ke saath list (Sales.Invoice)
    Task<IEnumerable<SugarLoadingSlipListItemDto>> GetAllAsync(SugarLoadingSlipListFilterDto filter);

    // Header + Invoice_Grade + Inv_Duties (data period SP ke andar handle hota hai)
    Task<SugarLoadingSlipEntry?> GetByIdAsync(int productCode, long id);

    Task<CommonResponse> AddAsync(SugarLoadingSlipEntry entity);
    Task<CommonResponse> UpdateAsync(SugarLoadingSlipEntry entity);
    Task<CommonResponse> DeleteAsync(int productCode, long id);

    // Sales.CONTROL.Cn_Last_SugarSale_Invoice + 1 (jo number Invoice mein already ho use skip karke), data period ke andar
    Task<long> GetNextNumberAsync(int productCode, short dataPeriod);

    // Pay RECD No + Dataperiod -> Payment_Receipt + Party + Sale_Advice + SA_QUOTA
    Task<SugarLoadingSlipPaymentReceiptLookupDto?> GetPaymentReceiptLookupAsync(
        int productCode, long paymentReceiptNo, int paymentReceiptDataPeriod);

    // Deal No (Pay RECD No blank) -> Sale_Advice
    Task<SugarLoadingSlipDealLookupDto?> GetDealLookupAsync(long dealNo, short dataPeriod);

    // Product_Codes + Duties for product / sale type / tax type
    Task<IEnumerable<SugarLoadingSlipDutyMasterDto>> GetDutyMasterAsync(
        int productCode, int saleType, int taxType);

    // Dropdown lookups (SP se)
    Task<IEnumerable<SugarLoadingSlipLookupDto>> GetPartiesAsync();
    Task<IEnumerable<SugarLoadingSlipLookupDto>> GetStocksAsync(int productCode, int? gradeCode);
}
