using System.Net;
using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;

//==============================UI@Services===================================
namespace DigisureERP.UI.Services.Sales.Master;

public partial class SalesApiClient
{
    private static CommonResponse EmptyOrderResponse() => new()
    {
        Success = false,
        Message = "Empty response received from API.", 
        Code = "505"
    };

    public async Task<List<SaleOrderListDto>> GetSaleOrderAsync(int? FinancialYearID)
        => await _http.GetFromJsonAsync<List<SaleOrderListDto>>(
            $"api/sales/activities/sale-order?FinancialYearID={FinancialYearID}") ?? new();

    public async Task<SaleOrderDto?> GetSaleOrderByIdAsync(int id, int DataPeriod)
    {
        var res = await _http.GetAsync($"api/sales/activities/sale-order/{id}?DataPeriod={DataPeriod}");
        if (res.StatusCode == HttpStatusCode.NotFound) return null;
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<SaleOrderDto>();
    }

    public async Task<List<AgentLookupDto>> GetSaleOrderPartiesAsync()
        => await _http.GetFromJsonAsync<List<AgentLookupDto>>("api/sales/activities/sale-order/parties") ?? new();

    public async Task<int> GetNextSaleOrderNumberAsync(int? DataPeriod)
    {
        var res = await _http.GetFromJsonAsync<NextNumberResponse>(
            $"api/sales/activities/sale-order/next-number?DataPeriod={DataPeriod}");
        return res?.NextNumber ?? 1;
    }

    public async Task<CommonResponse> CreateSaleOrderAsync(SaleOrderCreateDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/sales/activities/sale-order", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>() ?? EmptyOrderResponse();
    }

    public async Task<CommonResponse> UpdateSaleOrderAsync(int id, int DataPeriod, SaleOrderUpdateDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/sales/activities/sale-order/{id}?DataPeriod={DataPeriod}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>() ?? EmptyOrderResponse();
    }

    public async Task<CommonResponse> DeleteSaleOrderAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/sales/activities/sale-order/{id}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>() ?? EmptyOrderResponse();
    }

    public async Task<CommonResponse> SendSaleOrderForApproval(int id, int DataPeriod)
    {
        var res = await _http.PostAsJsonAsync(
            $"api/sales/activities/sale-order/SendForApproval?id={id}&DataPeriod={DataPeriod}", new { });
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>() ?? EmptyOrderResponse();
    }
}
