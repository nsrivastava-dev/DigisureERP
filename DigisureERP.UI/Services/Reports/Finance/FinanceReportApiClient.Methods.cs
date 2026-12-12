using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.DTOs.Reports.Finance;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace DigisureERP.UI.Services
{
    public partial class DigisureERPApiClient
    {


        #region Direct Purchase
        public async Task<List<DirectPurchaseReportResponseDto>> DirectPurchaseReportAsync(
     DirectPurchaseReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Finance/Reports/FinanceDirectPurchase",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<DirectPurchaseReportResponseDto>>()
                   ?? new List<DirectPurchaseReportResponseDto>();
        }
        #endregion


        #region Sales Register
        public async Task<List<SalesRegisterReportResponseDto>> SalesRegisterReportAsync(
     DirectPurchaseReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Finance/Reports/FinanceSalesRegister",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<SalesRegisterReportResponseDto>>()
                   ?? new List<SalesRegisterReportResponseDto>();
        }

        #endregion

        #region Purchase Register
        public async Task<List<PurchaseRegisterReportResponseDto>> PurchaseRegisterReportAsync(
     DirectPurchaseReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Finance/Reports/FinancePurchaseRegister",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<PurchaseRegisterReportResponseDto>>()
                   ?? new List<PurchaseRegisterReportResponseDto>();
        }

        #endregion

     //   #region Freight Register
     //   public async Task<List<FreightRegisterReportResponseDto>> FreightRegisterReportAsync(
     //DirectPurchaseReportRequestDto req)
     //   {
     //       var response = await _http.PostAsJsonAsync(
     //           "api/Finance/Reports/FinanceFreightRegister",
     //           req);

     //       response.EnsureSuccessStatusCode();

     //       return await response.Content.ReadFromJsonAsync<List<FreightRegisterReportResponseDto>>()
     //              ?? new List<FreightRegisterReportResponseDto>();
     //   }

     //   #endregion

        #region Freight Register1
        public async Task<List<FreightRegisterReportResponseDto1>> FreightRegisterReportAsync1(
     DirectPurchaseReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/Finance/Reports/FinanceFreightRegister1",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<FreightRegisterReportResponseDto1>>()
                   ?? new List<FreightRegisterReportResponseDto1>();
        }

        #endregion
    }
}
