using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.Gate.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services;

// Feature methods for "User ".
// NOTE: mark your existing DigisureERPApiClient class declaration as `partial`
// so these methods join it (they share its private HttpClient _http).
public partial class DigisureERPApiClient
{
    public async Task<List<Gate_UserDto>> GetUserAsync()
        => await _http.GetFromJsonAsync<List<Gate_UserDto>>("api/Gate/Master/user") ?? new();

    public async Task<CommonResponse> CreateUserAsync(Gate_CreateUserDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Gate/Master/user", dto);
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

    public async Task<CommonResponse> UpdateUserAsync(string id, Gate_UpdateUserDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Gate/Master/user/{id}", dto);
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

    public async Task<CommonResponse> DeleteUserAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/Gate/Master/user/{id}");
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