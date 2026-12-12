using System.Net;
using System.Net.Http.Json;

//using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;

//==============================UI@Services===================================
//== AUTHOR NAME : GAURAV  SHUKLA
//== CREATE DATE : 06 Oct 2026
//============================================================================
namespace DigisureERP.UI.Services.Sales.Master;

// Feature methods for "Sale Advice" — partial extension of SalesApiClient.
public partial class SalesApiClient
{
    #region GetSaleAdviceAsync

    // API GetAll SaleAdviceListDto return karta hai (master x detail join)
    public async Task<List<SaleAdviceListDto>> GetSaleAdviceAsync(int? FinancialYearID)
        => await _http.GetFromJsonAsync<List<SaleAdviceListDto>>(
            $"api/sales/activities/sale-advice?FinancialYearID={FinancialYearID}") ?? new();

    #endregion

    #region GetSaleAdviceByIdAsync

    // Edit modal ke liye: header + details. Not found par null.
    public async Task<SaleAdviceDto?> GetSaleAdviceByIdAsync(int id,int DataPeriod)
    {
        var res = await _http.GetAsync($"api/sales/activities/sale-advice/{id}?DataPeriod={DataPeriod}");

        if (res.StatusCode == HttpStatusCode.NotFound)
            return null;

        res.EnsureSuccessStatusCode();

        return await res.Content.ReadFromJsonAsync<SaleAdviceDto>();
    }

    #endregion

    #region GetSaleAdviceAgentsAsync

    public async Task<List<AgentLookupDto>> GetSaleAdviceAgentsAsync()
        => await _http.GetFromJsonAsync<List<AgentLookupDto>>(
            "api/sales/activities/sale-advice/agents") ?? new();

    #endregion

    #region GetNextSaleAdviceNumberAsync

    private sealed class NextNumberResponse
    {
        public int NextNumber { get; set; }
    }

    public async Task<int> GetNextSaleAdviceNumberAsync(int? DataPeriod)
    {
        var res = await _http.GetFromJsonAsync<NextNumberResponse>(
            $"api/sales/activities/sale-advice/next-number?DataPeriod={DataPeriod}");

        return res?.NextNumber ?? 1;
    }

    #endregion

    #region CreateSaleAdviceAsync

    public async Task<CommonResponse> CreateSaleAdviceAsync(
        SaleAdviceCreateDto dto)
    {
        var res = await _http.PostAsJsonAsync(
            "api/sales/activities/sale-advice", dto);

        res.EnsureSuccessStatusCode();

        var response =
            await res.Content.ReadFromJsonAsync<CommonResponse>();

        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    #endregion

    #region UpdateSaleAdviceAsync

    public async Task<CommonResponse> UpdateSaleAdviceAsync(
        int id
        , int DataPeriod,
        SaleAdviceUpdateDto dto)
    {
        var res = await _http.PostAsJsonAsync(
            $"api/sales/activities/sale-advice/{id}?DataPeriod={DataPeriod}", dto);

        res.EnsureSuccessStatusCode();

        var response =
            await res.Content.ReadFromJsonAsync<CommonResponse>();

        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    #endregion

    #region DeleteSaleAdviceAsync

    public async Task<CommonResponse> DeleteSaleAdviceAsync(int id)
    {
        var res = await _http.DeleteAsync(
            $"api/sales/activities/sale-advice/{id}");

        res.EnsureSuccessStatusCode();

        var response =
            await res.Content.ReadFromJsonAsync<CommonResponse>();

        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    #endregion

    #region Send Advice For Approval
    public async Task<CommonResponse> SendAdviceForApproval(
       int id, int DataPeriod)
    {
        var res = await _http.PostAsJsonAsync(
            $"api/sales/activities/sale-advice/SendAdviceForApproval?id={id}&DataPeriod={DataPeriod}", new { });

        res.EnsureSuccessStatusCode();

        var response =
            await res.Content.ReadFromJsonAsync<CommonResponse>();

        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }
    #endregion
}
