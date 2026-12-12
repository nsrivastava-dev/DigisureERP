using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    public async Task<List<TrialGroupDto>> GetTrialGroupsAsync()
        => await _http.GetFromJsonAsync<List<TrialGroupDto>>("api/Finance/Master/TrialGroups") ?? new();

    public async Task<CommonResponse> CreateTrialGroupAsync(CreateTrialGroupDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Master/TrialGroups", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response.", Code = "505" };
    }

    public async Task<CommonResponse> UpdateTrialGroupAsync(string code, UpdateTrialGroupDto dto)
    {
        var res = await _http.PutAsJsonAsync($"api/Finance/Master/TrialGroups/{code}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response.", Code = "505" };
    }

    public async Task<List<CheckChildRecordsResultDto>> DeleteTrialGroupAsync(string code)
    {
        var res = await _http.DeleteAsync($"api/Finance/Master/TrialGroups/{code}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>()
            ?? new List<CheckChildRecordsResultDto>();
    }

}
