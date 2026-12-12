using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;
public partial class FinanceApiClient
{
    #region GetPartyTypePdfAsync    
    public async Task<byte[]> GetPartyTypePdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/partytype/ReportPdf");
    }
    #endregion

    #region GetPartyTypeExcelAsync    
    public async Task<byte[]> GetPartyTypeExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/partytype/ReportExcel");
    }
    #endregion

    #region GetPartyTypeLookupAsync
    public async Task<List<Finance_PartyTypeLookupDto>> GetPartyTypeLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Finance_PartyTypeLookupDto>>("api/finance/master/partytype/GetLookup") ?? new List<Finance_PartyTypeLookupDto>();
    }
    #endregion

    #region GetPartyTypeAsync
    public async Task<List<Finance_PartyTypeDto>> GetPartyTypeAsync()
        => await _http.GetFromJsonAsync<List<Finance_PartyTypeDto>>("api/finance/master/partytype") ?? new();
    #endregion

    #region GetByIdPartyTypeAsync
    public async Task<Finance_PartyTypeDto> GetByIdPartyTypeAsync(string id)
    {
        var res = await _http.GetAsync($"api/finance/master/partytype/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Finance_PartyTypeDto>();

        return response ?? new Finance_PartyTypeDto();
    }
    #endregion

    #region CreatePartyTypeAsync

    // The API returns a CommonResponse ({ message, success, code }), not an
    // { id } envelope — parse it as such instead of pulling a non-existent
    // "id" property (that mismatch threw *after* the DB insert had already
    // committed, which is what made a successful write look like an error).
    public async Task<CommonResponse> CreatePartyTypeAsync(Finance_CreatePartyTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/finance/master/partytype", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }

    #endregion

    #region UpdatePartyTypeAsync
    public async Task<CommonResponse> UpdatePartyTypeAsync(string id, Finance_UpdatePartyTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/finance/master/partytype/{id}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }
    #endregion

    #region DeletePartyTypeAsync
    public async Task<List<CheckChildRecordsResultDto>> DeletePartyTypeAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/finance/master/partytype/{id}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>()
            ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetPartyTypeDetail

    #endregion
}