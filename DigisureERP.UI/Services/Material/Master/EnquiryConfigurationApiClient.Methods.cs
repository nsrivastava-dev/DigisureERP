using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services;

// Feature methods for "Account Group".
// NOTE: mark your existing DigisureERPApiClient class declaration as `partial`
// so these methods join it (they share its private HttpClient _http).
public partial class DigisureERPApiClient
{
    public async Task<List<EnquiryConfigurationDto>> GetEnquiryConfigurationAsync()
        => await _http.GetFromJsonAsync<List<EnquiryConfigurationDto>>("api/Material/Master/EnquiryConfiguration") ?? new();

    public async Task<CommonResponse> CreateEnquiryConfigurationAsync(CreateEnquiryConfigurationDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Material/Master/EnquiryConfiguration", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code ="505"
        }; 
    }

    public async Task<CommonResponse> UpdateEnquiryConfigurationAsync(int id, UpdateEnquiryConfigurationDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Material/Master/EnquiryConfiguration/{id}", dto);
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

    public async Task<List<CheckChildRecordsResultDto>> DeleteEnquiryConfigurationAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/Material/Master/EnquiryConfiguration/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }

    public async Task<EnquiryConfigurationDto> GetEnquiryConfigurationByIdAsync(int id)
    {
        var res = await _http.GetAsync($"api/Material/Master/EnquiryConfiguration/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<EnquiryConfigurationDto>();

        return response?? new EnquiryConfigurationDto();
    }

}