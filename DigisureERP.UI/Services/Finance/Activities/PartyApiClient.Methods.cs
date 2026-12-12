using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

// Feature methods for "Party" (Finance / Activities transaction).
public partial class DigisureERPApiClient
{
    #region GetPartyPdfAsync
    public async Task<byte[]> GetPartyPdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/Party/ReportPdf");
    #endregion

    #region GetPartyExcelAsync
    public async Task<byte[]> GetPartyExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/Party/ReportExcel");
    #endregion

    #region GetPartiesAsync
    public async Task<List<PartyDto>> GetPartiesAsync()
        => await _http.GetFromJsonAsync<List<PartyDto>>("api/Finance/Activities/Party") ?? new();
    #endregion

    #region GetByIdPartyAsync
    public async Task<PartyDto> GetByIdPartyAsync(int id)
    {
        var res = await _http.GetAsync($"api/Finance/Activities/Party/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<PartyDto>();

        return response ?? new PartyDto();
    }
    #endregion


    #region GetPartyLookupAsync
    public async Task<List<PartyLookupDto>> GetPartyLookupAsync()
        => await _http.GetFromJsonAsync<List<PartyLookupDto>>("api/Finance/Activities/Party/GetLookup") ?? new();
    #endregion

    #region CreatePartyAsync
    public async Task<CommonResponse> CreatePartyAsync(CreatePartyDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/Party", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }
    #endregion

    #region UpdatePartyAsync
    public async Task<CommonResponse> UpdatePartyAsync(int id, UpdatePartyDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Activities/Party/{id}", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }
    #endregion

    #region DeletePartyAsync
    public async Task<CommonResponse> DeletePartyAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/Finance/Activities/Party/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }
    #endregion
}
