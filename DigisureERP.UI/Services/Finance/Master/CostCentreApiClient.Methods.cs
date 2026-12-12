using System.Net.Http.Json;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;

//== AUTHOR NAME : <Jaya Srivastava>

namespace DigisureERP.UI.Services;
public partial class DigisureERPApiClient
{
    #region Main Cost Head 

    #region GetMainCostHeadPdfAsync
    public async Task<byte[]> GetMainCostHeadPdfAsync()
    {
        return await _http.GetByteArrayAsync("api/Finance/Master/MainCostHead/ReportPdf");
    }
    #endregion

    #region GetMainCostHeadExcelAsync
    public async Task<byte[]> GetMainCostHeadExcelAsync()
    {
        return await _http.GetByteArrayAsync("api/Finance/Master/MainCostHead/ReportExcel");
    }
    #endregion

    #region GetMainCostHeadsAsync
    public async Task<List<MainCostHeadDto>> GetMainCostHeadsAsync()
        => await _http.GetFromJsonAsync<List<MainCostHeadDto>>("api/Finance/Master/MainCostHead") ?? new();
    #endregion

    #region GetMainCostHeadByCodeAsync
    public async Task<MainCostHeadDto?> GetMainCostHeadByCodeAsync(string code)
    {
        return await _http.GetFromJsonAsync<MainCostHeadDto>(
            $"api/Finance/Master/MainCostHead/{Uri.EscapeDataString(code)}");
    }
    #endregion

    #region CreateMainCostHeadAsync
    public async Task<CommonResponse> CreateMainCostHeadAsync(CreateMainCostHeadDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Master/MainCostHead", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
    }
    #endregion

    #region UpdateMainCostHeadAsync
    public async Task<CommonResponse> UpdateMainCostHeadAsync(string code, UpdateMainCostHeadDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Master/MainCostHead/{Uri.EscapeDataString(code)}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
    }
    #endregion

    #region DeleteMainCostHeadAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteMainCostHeadAsync(string code)
    {
        var res = await _http.DeleteAsync($"api/Finance/Master/MainCostHead/{Uri.EscapeDataString(code)}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>() ?? new();
    }
    #endregion

    #endregion

    #region Detail Cost Head

    #region GetDetailCostHeadPdfAsync
    public async Task<byte[]> GetDetailCostHeadPdfAsync()
    {
        return await _http.GetByteArrayAsync("api/Finance/Master/DetailCostHead/ReportPdf");
    }
    #endregion

    #region GetDetailCostHeadExcelAsync
    public async Task<byte[]> GetDetailCostHeadExcelAsync()
    {
        return await _http.GetByteArrayAsync("api/Finance/Master/DetailCostHead/ReportExcel");
    }
    #endregion

    #region GetDetailCostHeadsAsync
    public async Task<List<DetailCostHeadDto>> GetDetailCostHeadsAsync()
        => await _http.GetFromJsonAsync<List<DetailCostHeadDto>>("api/Finance/Master/DetailCostHead") ?? new();
    #endregion

    #region GetDetailCostHeadsLookupAsync
    public async Task<List<DetailCostHeadLookupDto>> GetDetailCostHeadsLookupAsync()
        => await _http.GetFromJsonAsync<List<DetailCostHeadLookupDto>>("api/Finance/Master/DetailCostHead/GetLookup") ?? new();
    #endregion

    #region GetDetailCostHeadByCodeAsync
    public async Task<DetailCostHeadDto?> GetDetailCostHeadByCodeAsync(string code)
    {
        return await _http.GetFromJsonAsync<DetailCostHeadDto>(
            $"api/Finance/Master/DetailCostHead/{Uri.EscapeDataString(code)}");
    }
    #endregion

    #region CreateDetailCostHeadAsync
    public async Task<CommonResponse> CreateDetailCostHeadAsync(CreateDetailCostHeadDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Master/DetailCostHead", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
    }
    #endregion

    #region UpdateDetailCostHeadAsync
    public async Task<CommonResponse> UpdateDetailCostHeadAsync(string code, UpdateDetailCostHeadDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Master/DetailCostHead/{Uri.EscapeDataString(code)}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
    }
    #endregion

    #region DeleteDetailCostHeadAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteDetailCostHeadAsync(string code)
    {
        var res = await _http.DeleteAsync($"api/Finance/Master/DetailCostHead/{Uri.EscapeDataString(code)}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>() ?? new();
    }
    #endregion
    #endregion

    #region Cost Centre

    #region GetCostCentrePdfAsync
    public async Task<byte[]> GetCostCentrePdfAsync()
    {
        return await _http.GetByteArrayAsync("api/Finance/Master/CostCentre/ReportPdf");
    }
    #endregion

    #region GetCostCentreExcelAsync
    public async Task<byte[]> GetCostCentreExcelAsync()
    {
        return await _http.GetByteArrayAsync("api/Finance/Master/CostCentre/ReportExcel");
    }
    #endregion

    #region GetCostCentresAsync
    public async Task<List<CostCentreDto>> GetCostCentresAsync()
        => await _http.GetFromJsonAsync<List<CostCentreDto>>("api/Finance/Master/CostCentre") ?? new();
    #endregion

    #region GetCostCentreByKeyAsync
    public async Task<CostCentreDto?> GetCostCentreByKeyAsync(string detailHead, short code)
    {
        return await _http.GetFromJsonAsync<CostCentreDto>(
            $"api/Finance/Master/CostCentre/{Uri.EscapeDataString(detailHead)}/{code}");
    }
    #endregion

    #region CreateCostCentreAsync
    public async Task<CommonResponse> CreateCostCentreAsync(CreateCostCentreDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Master/CostCentre", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
    }
    #endregion

    #region UpdateCostCentreAsync
    public async Task<CommonResponse> UpdateCostCentreAsync(string detailHead, short code, UpdateCostCentreDto dto)
    {
        var res = await _http.PostAsJsonAsync(
            $"api/Finance/Master/CostCentre/{Uri.EscapeDataString(detailHead)}/{code}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
    }
    #endregion

    #region DeleteCostCentreAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteCostCentreAsync(string detailHead, short code)
    {
        var res = await _http.DeleteAsync(
            $"api/Finance/Master/CostCentre/{Uri.EscapeDataString(detailHead)}/{code}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>() ?? new();
    }
    #endregion


    #endregion
}
