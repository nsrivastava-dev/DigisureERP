using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services.Material.Master;
public partial class MaterialApiClient
{

    // ── Department ──────────────────────────────────────────────────

    public async Task<List<dynamic>> GetDepartmentListAsync()
        => await _http.GetFromJsonAsync<List<dynamic>>($"api/masterialcostsetup/department") ?? [];

    public async Task<dynamic?> GetDepartmentByIdAsync(string id)
        => await _http.GetFromJsonAsync<dynamic>($"api/masterialcostsetup/department/{id}");

    public async Task<dynamic> CreateDepartmentAsync(object dto)
    {
        var r = await _http.PostAsJsonAsync($"api/masterialcostsetup/department", dto);
        r.EnsureSuccessStatusCode();
        var response = await r.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    public async Task<dynamic> UpdateDepartmentAsync(string id, object dto)
    {
        var r = await _http.PostAsJsonAsync($"api/masterialcostsetup/department/{id}", dto);
        r.EnsureSuccessStatusCode();
        var response = await r.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    public async Task<List<CheckChildRecordsResultDto>> DeleteDepartmentAsync(string id)
    {
        var r = await _http.DeleteAsync($"api/masterialcostsetup/department/{id}");
        r.EnsureSuccessStatusCode();
        var response = await r.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new List<CheckChildRecordsResultDto>();
    }

    // ── Section ──────────────────────────────────────────────────

    public async Task<List<dynamic>> GetSectionListAsync()
    {
        var url = $"api/masterialcostsetup/sections";
        return await _http.GetFromJsonAsync<List<dynamic>>(url) ?? [];
    }

    public async Task<dynamic?> GetSectionByIdAsync(string id)
        => await _http.GetFromJsonAsync<dynamic>($"api/masterialcostsetup/sections/{id}");

    public async Task<dynamic> CreateSectionAsync(object dto)
    {
        var r = await _http.PostAsJsonAsync($"api/masterialcostsetup/sections", dto);
        r.EnsureSuccessStatusCode();
        var response = await r.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    public async Task<dynamic> UpdateSectionAsync(string id, object dto)
    {
        var r = await _http.PostAsJsonAsync($"api/masterialcostsetup/sections/{id}", dto);
        r.EnsureSuccessStatusCode();
        var response = await r.Content.ReadFromJsonAsync<CommonResponse>();
        
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    public async Task<List<CheckChildRecordsResultDto>> DeleteSectionAsync(string id)
    {
        var r = await _http.DeleteAsync($"api/masterialcostsetup/sections/{id}");
        r.EnsureSuccessStatusCode();
        var response = await r.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }

    // ── Station ──────────────────────────────────────────────────

    public async Task<List<dynamic>> GetStationListAsync()
    {
        var url = $"api/masterialcostsetup/station";
        return await _http.GetFromJsonAsync<List<dynamic>>(url) ?? [];
    }

    public async Task<dynamic?> GetStationByIdAsync(string id)
        => await _http.GetFromJsonAsync<dynamic>($"api/masterialcostsetup/station/{id}");

    public async Task<dynamic> CreateStationAsync(object dto)
    {
        var r = await _http.PostAsJsonAsync($"api/masterialcostsetup/Station", dto);
        r.EnsureSuccessStatusCode();
        var response = await r.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    public async Task<dynamic> UpdateStationAsync(string id, object dto)
    {
        var r = await _http.PostAsJsonAsync($"api/masterialcostsetup/Station/{id}", dto);
        r.EnsureSuccessStatusCode();
        var response = await r.Content.ReadFromJsonAsync<CommonResponse>();

        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    public async Task<List<CheckChildRecordsResultDto>> DeleteStationAsync(string id)
    {
        var r = await _http.DeleteAsync($"api/masterialcostsetup/Station/{id}");
        r.EnsureSuccessStatusCode();
        var response = await r.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }



    // ── CCentre ──────────────────────────────────────────────────

    public async Task<List<dynamic>> GetCCentreListAsync()
    {
        var url = $"api/masterialcostsetup/ccentre";
        return await _http.GetFromJsonAsync<List<dynamic>>(url) ?? [];
    }

    public async Task<dynamic?> GetCCentreByIdAsync(string id)
        => await _http.GetFromJsonAsync<dynamic>($"api/masterialcostsetup/ccentre/{id}");

    public async Task<dynamic> CreateCCentreAsync(object dto)
    {
        var r = await _http.PostAsJsonAsync($"api/masterialcostsetup/ccentre", dto);
        r.EnsureSuccessStatusCode();
        var response = await r.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    public async Task<dynamic> UpdateCCentreAsync(string id, object dto)
    {
        var r = await _http.PostAsJsonAsync($"api/masterialcostsetup/ccentre/{id}", dto);
        r.EnsureSuccessStatusCode();
        var response = await r.Content.ReadFromJsonAsync<CommonResponse>();

        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    public async Task<List<CheckChildRecordsResultDto>> DeleteCCentreAsync(string id)
    {
        var r = await _http.DeleteAsync($"api/masterialcostsetup/ccentre/{id}");
        r.EnsureSuccessStatusCode();
        var response = await r.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }



}