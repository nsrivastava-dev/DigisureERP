using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services;
public partial class DigisureERPApiClient
{
    #region GetCostOfProductionPdfAsync
    public async Task<byte[]> GetCostOfProductionPdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Master/CostOfProduction/ReportPdf");
    #endregion

    #region GetCostOfProductionExcelAsync
    public async Task<byte[]> GetCostOfProductionExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Master/CostOfProduction/ReportExcel");
    #endregion

    #region GetCostOfProductionsAsync
    public async Task<List<CostOfProductionDto>> GetCostOfProductionsAsync()
        => await _http.GetFromJsonAsync<List<CostOfProductionDto>>("api/Finance/Master/CostOfProduction") ?? new();
    #endregion


    #region GetByIdCostOfProductionsAsync
    public async Task<CostOfProductionDto> GetByIdCostOfProductionAsync(short id)
    {
        var res = await _http.GetAsync($"api/Finance/Master/CostOfProduction/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CostOfProductionDto>();

        return response ?? new CostOfProductionDto();
    }
    #endregion

    #region CreateCostOfProductionAsync
    public async Task<CommonResponse> CreateCostOfProductionAsync(CreateCostOfProductionDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Master/CostOfProduction", dto);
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

    #region UpdateCostOfProductionAsync
    public async Task<CommonResponse> UpdateCostOfProductionAsync(short id, UpdateCostOfProductionDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Master/CostOfProduction/{id}", dto);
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

    #region DeleteCostOfProductionAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteCostOfProductionAsync(short id)
    {
        var res = await _http.DeleteAsync($"api/Finance/Master/CostOfProduction/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetCostOfProductionsLookupAsync
    public async Task<List<CostOfProductionLookupDto>> GetCostOfProductionsLookupAsync()
        => await _http.GetFromJsonAsync<List<CostOfProductionLookupDto>>("api/Finance/Master/CostOfProduction/GetLookup") ?? new();
    #endregion

}
