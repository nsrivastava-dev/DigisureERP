using DigisureERP.Application.DTOs.Reports.Sales;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace DigisureERP.UI.Services
{
    public partial class DigisureERPApiClient
    {

        #region SIR Register
        public async Task<List<SIRRegisterReportResponseDto>> SIRRegisterReportAsync(
            SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/SalesSIRRegister",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<SIRRegisterReportResponseDto>>()
                   ?? new List<SIRRegisterReportResponseDto>();
        }
        #endregion

        #region SIR Register 1
        public async Task<List<SIRRegisterReportResponseDto1>> SIRRegisterReportAsync1(
            SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/SalesSIRRegister1",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<SIRRegisterReportResponseDto1>>()
                   ?? new List<SIRRegisterReportResponseDto1>();
        }
        #endregion


        #region Sales Advice
        public async Task<List<SalesAdviceReportResponseDto>> SalesAdviceReportAsync(
            SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/SalesAdvice",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<SalesAdviceReportResponseDto>>()
                   ?? new List<SalesAdviceReportResponseDto>();
        }
        #endregion

        #region Party Ledger
        public async Task<List<SalesPartyLedgerBalanceResponseDto>> PartyLedgerReportAsync(
            SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/PartyLedger",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<SalesPartyLedgerBalanceResponseDto>>()
                   ?? new List<SalesPartyLedgerBalanceResponseDto>();
        }
        #endregion

        #region Sugar Sale Account Register
        public async Task<List<SugarSaleAccountRegisterReportResponseDto>> SugarSaleAccountRegisterReportAsync(
         SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/SalesSugarSaleAccountRegister",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<SugarSaleAccountRegisterReportResponseDto>>()
                   ?? new List<SugarSaleAccountRegisterReportResponseDto>();
        }
        #endregion

        #region Stock Status
        public async Task<List<StockStatusReportResponseDto>> StockStatusReportAsync(
     SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/SalesStockStatus",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<StockStatusReportResponseDto>>()
                   ?? new List<StockStatusReportResponseDto>();
        }
        #endregion

        #region Sugar Sale Register
        public async Task<List<SugarSaleRegisterReportResponseDto>> SugarSaleRegisterReportAsync(
        SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/SalesSugarSaleRegister",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<SugarSaleRegisterReportResponseDto>>()
                   ?? new List<SugarSaleRegisterReportResponseDto>();
        }
        #endregion


       #region Closing Sugar Stock
      public async Task<List<SalesClosingSugarStockResponseDto>> ClosingSugarStockReportAsync(
      SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/SalesClosingSugarStock",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<SalesClosingSugarStockResponseDto>>()
                   ?? new List<SalesClosingSugarStockResponseDto>();
        }
        #endregion


       #region Agent wise Despatch Free Sale Sugar
        public async Task<List<AgentwiseDespatchFreeSaleSugarReportResponseDto>> AgentWiseDespatchFreeSaleSugarReportAsync(
      SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/AgentwiseDespatchFreeSaleSugar",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<AgentwiseDespatchFreeSaleSugarReportResponseDto>>()
                   ?? new List<AgentwiseDespatchFreeSaleSugarReportResponseDto>();
        }
        #endregion


        #region Release Order Sales Summary
        public async Task<List<ReleaseOrderSalesSummaryReportResponseDto>> ReleaseOrderSalesSummaryReportAsync(
        SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/ReleaseOrderSalesSummary",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<ReleaseOrderSalesSummaryReportResponseDto>>()
                   ?? new List<ReleaseOrderSalesSummaryReportResponseDto>();
        }
        #endregion


        #region Agent Sale Summary
        public async Task<List<AgentSaleSummaryReportResponseDto>> AgentSaleSummaryReportAsync(
        SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/AgentSaleSummary",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<AgentSaleSummaryReportResponseDto>>()
                   ?? new List<AgentSaleSummaryReportResponseDto>();
        }
        #endregion


        #region Product Type Sale Summary
        public async Task<List<ProductTypeSaleSummaryReportResponseDto>> ProductTypeSaleSummaryReportAsync(
        SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/ProductTypeSaleSummary",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<ProductTypeSaleSummaryReportResponseDto>>()
                   ?? new List<ProductTypeSaleSummaryReportResponseDto>();
        }
        #endregion


        #region Sale Order Report
        public async Task<List<SaleOrderReportResponseDto>> SaleOrderReportAsync(
           SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/SaleOrder",
                req);

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<SaleOrderReportResponseDto>>()
                   ?? new List<SaleOrderReportResponseDto>();
        }

        #endregion

        #region Daily Production Report
        public async Task<List<DailyProductionReportResponseDto>> DailyProductionReportAsync(
           SIRRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Sales/Reports/DailyProductionReport",
                req);

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<DailyProductionReportResponseDto>>()
                   ?? new List<DailyProductionReportResponseDto>();
        }

        #endregion
    }
}
