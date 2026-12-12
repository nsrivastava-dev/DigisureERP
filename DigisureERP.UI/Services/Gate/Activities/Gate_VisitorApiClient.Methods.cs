using DigisureERP.Application.DTOs.Gate.Activities;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    public async Task<List<Gate_VisitorDto>> GetVisitorAsync()
    => await _http.GetFromJsonAsync<List<Gate_VisitorDto>>(
    "api/Gate/Activities/visitor") ?? new();

public async Task<CommonResponse> CreateVisitorAsync(
    Gate_CreateVisitorDto dto)
    {
        var res = await _http.PostAsJsonAsync(
            "api/Gate/Activities/visitor",
            dto);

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

    public async Task<CommonResponse> UpdateVisitorAsync(
        decimal id,
        Gate_UpdateVisitorDto dto)
    {
        var res = await _http.PostAsJsonAsync(
            $"api/Gate/Activities/visitor/{id}",
            dto);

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

    public async Task<CommonResponse> DeleteVisitorAsync(
        decimal id)
    {
        var res = await _http.DeleteAsync(
            $"api/Gate/Activities/visitor/{id}");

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


}
