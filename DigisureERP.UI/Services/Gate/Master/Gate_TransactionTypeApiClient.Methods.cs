using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.Gate.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services;

// Feature methods for "TransactionType ".
// NOTE: mark your existing DigisureERPApiClient class declaration as `partial`
// so these methods join it (they share its private HttpClient _http).
public partial class DigisureERPApiClient
{
    public async Task<List<Gate_TransactionTypeDto>> GetTransactionTypeAsync()
        => await _http.GetFromJsonAsync<List<Gate_TransactionTypeDto>>("api/Gate/Master/transactiontype") ?? new();

    public async Task<CommonResponse> CreateTransactionTypeAsync(Gate_CreateTransactionTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Gate/Master/transactiontype", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    public async Task<CommonResponse> UpdateTransactionTypeAsync(string id, Gate_UpdateTransactionTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Gate/Master/transactiontype/{id}", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    public async Task<CommonResponse> DeleteTransactionTypeAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/Gate/Master/transactiontype/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();

        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

}