using DigisureERP.Application.DTOs.Reports.Material;
using static System.Net.WebRequestMethods;

namespace DigisureERP.UI.Services
{
    public partial class DigisureERPApiClient
    {

        #region Material Purchase Order Details
        public async Task<List<PurchaseOrderDetailsReportResponseDto>> PurchaseOrderDetailsReportAsync(
     PurchaseOrderDetailsReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Material/Reports/MaterialPurchaseOrderDetails",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<PurchaseOrderDetailsReportResponseDto>>()
                   ?? new List<PurchaseOrderDetailsReportResponseDto>();
        }
        #endregion


        #region Material Purchase Order LOI
        public async Task<List<PurchaseOrderLOIReportResponseDto>> PurchaseOrderLOIReportAsync(
     PurchaseOrderDetailsReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Material/Reports/MaterialPurchaseOrderLOI",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<PurchaseOrderLOIReportResponseDto>>()
                   ?? new List<PurchaseOrderLOIReportResponseDto>();
        }

        #endregion


        #region Material Contractor Chargeable
        public async Task<List<ContractorChargeableReportResponseDto>> ContractorChargeableReportAsync(
     PurchaseOrderDetailsReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Material/Reports/MaterialContractorChargeable",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<ContractorChargeableReportResponseDto>>()
                   ?? new List<ContractorChargeableReportResponseDto>();
        }

        #endregion


        #region Material Indent
        public async Task<List<IndentReportResponseDto>>IndentReportAsync(
     PurchaseOrderDetailsReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Material/Reports/MaterialIndent",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<IndentReportResponseDto>>()
                   ?? new List<IndentReportResponseDto>();
        }

        #endregion 


        #region Material NRGP_RGP
        public async Task<List<NRGP_RGPReportResponseDto>> NRGP_RGPReportAsync(
     PurchaseOrderDetailsReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Material/Reports/MaterialNRGP_RGP",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<NRGP_RGPReportResponseDto>>()
                   ?? new List<NRGP_RGPReportResponseDto>();
        }

        #endregion


        #region Material Pending PO
        public async Task<List<PendingPOReportResponseDto>> PendingPOReportAsync(
     PurchaseOrderDetailsReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Material/Reports/MaterialPendingPO",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<PendingPOReportResponseDto>>()
                   ?? new List<PendingPOReportResponseDto>();
        }

        #endregion 


        #region Material Pending PR
        public async Task<List<PendingPRReportResponseDto>> PendingPRReportAsync(
     PurchaseOrderDetailsReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Material/Reports/MaterialPendingPR",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<PendingPRReportResponseDto>>()
                   ?? new List<PendingPRReportResponseDto>();
        }

        #endregion


        #region Material Receipt Register
        public async Task<List<ReceiptRegisterReportResponseDto>> ReceiptRegisterReportAsync(
     PurchaseOrderDetailsReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Material/Reports/MaterialReceiptRegister",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<ReceiptRegisterReportResponseDto>>()
                   ?? new List<ReceiptRegisterReportResponseDto>();
        }

        #endregion


        #region Material Stock Inventory
        public async Task<List<StockInventoryReportResponseDto>> StockInventoryReportAsync()
        {
            var response = await _http.PostAsync("api/Material/Reports/MaterialStockInventory",null);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<StockInventoryReportResponseDto>>()
                   ?? new List<StockInventoryReportResponseDto>();
        }

        #endregion


        #region Material Stock Ledger Summary
        public async Task<List<StockLedgerSummaryReportResponseDto>> StockLedgerSummaryReportAsync(
     PurchaseOrderDetailsReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Material/Reports/MaterialStockLedgerSummary",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<StockLedgerSummaryReportResponseDto>>()
                   ?? new List<StockLedgerSummaryReportResponseDto>();
        }

        #endregion


        #region Material Purchase Order Register
        public async Task<List<PurchaseOrderRegisterReportResponseDto>> PurchaseOrderRegisterReportAsync(
        PurchaseOrderDetailsReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Material/Reports/MaterialPurchaseOrderRegister",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<PurchaseOrderRegisterReportResponseDto>>()
                   ?? new List<PurchaseOrderRegisterReportResponseDto>();
        }
        #endregion


        #region Quotation Comparative Report
        public async Task<List<QuotationComparativeReportRowDto>> QuotationComparativeReportAsync(
        QuotationComparativeReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Material/Reports/QuotationComparativeReport",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<QuotationComparativeReportRowDto>>()
                   ?? new List<QuotationComparativeReportRowDto>();
        }
        #endregion


        #region Stock Position Receipt Issue Report
        public async Task<List<StockPositionReportRowDto>> StockPositionReportAsync(
        StockPositionReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Material/Reports/StockPositionReport",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<StockPositionReportRowDto>>()
                   ?? new List<StockPositionReportRowDto>();
        }
        #endregion


    }
}
