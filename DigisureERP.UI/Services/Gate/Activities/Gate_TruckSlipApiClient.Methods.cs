using DigisureERP.Application.DTOs.Gate.Activities;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    public async Task<List<Gate_TruckSlipDto>> GetTruckSlipAsync()
        => await _http.GetFromJsonAsync<List<Gate_TruckSlipDto>>(
            "api/Gate/Activities/truckslip") ?? new();

    public async Task<CommonResponse> CreateTruckSlipAsync(
        Gate_CreateTruckSlipDto dto)
    {
        var res = await _http.PostAsJsonAsync(
            "api/Gate/Activities/truckslip",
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

    public async Task<CommonResponse> UpdateTruckSlipAsync(
        int id,
        Gate_UpdateTruckSlipDto dto)
    {
        var res = await _http.PostAsJsonAsync(
            $"api/Gate/Activities/truckslip/{id}",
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

    public async Task<CommonResponse> DeleteTruckSlipAsync(
        int id)
    {
        var res = await _http.DeleteAsync(
            $"api/Gate/Activities/truckslip/{id}");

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