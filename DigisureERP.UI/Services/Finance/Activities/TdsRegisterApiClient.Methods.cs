using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    #region GetTdsRegisterPdfAsync
    public async Task<byte[]> GetTdsRegisterPdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/TdsRegister/ReportPdf");
    #endregion

    #region GetTdsRegisterExcelAsync
    public async Task<byte[]> GetTdsRegisterExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/TdsRegister/ReportExcel");
    #endregion

    #region GetTdsRegistersAsync
    public async Task<List<TdsRegisterDto>> GetTdsRegistersAsync()
        => await _http.GetFromJsonAsync<List<TdsRegisterDto>>("api/Finance/Activities/TdsRegister") ?? new();
    #endregion


    #region GetByIdTdsRegisterAsync
    public async Task<TdsRegisterDto> GetByIdTdsRegisterAsync(DateTime trDate, int trSrNo)
    {
        var res = await _http.GetAsync($"api/Finance/Activities/TdsRegister/{trDate:yyyy-MM-dd}/{trSrNo}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<TdsRegisterDto>();

        return response ?? new TdsRegisterDto();
    }
    #endregion


    #region CreateTdsRegisterAsync
    public async Task<CommonResponse> CreateTdsRegisterAsync(CreateTdsRegisterDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/TdsRegister", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse 
            {
                Success = false,
                Message = "Empty response received from API.",
                Code = "505" 
            };
    }
    #endregion

    #region UpdateTdsRegisterAsync
    public async Task<CommonResponse> UpdateTdsRegisterAsync(DateTime trDate, int trSrNo, UpdateTdsRegisterDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Activities/TdsRegister/{trDate:yyyy-MM-dd}/{trSrNo}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse 
            {
                Success = false, 
                Message = "Empty response received from API.", 
                Code = "505" 
            };
    }
    #endregion

    #region DeleteTdsRegisterAsync
    public async Task<CommonResponse> DeleteTdsRegisterAsync(DateTime trDate, int trSrNo)
    {
        var res = await _http.DeleteAsync($"api/Finance/Activities/TdsRegister/{trDate:yyyy-MM-dd}/{trSrNo}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse 
            { 
                Success = false, 
                Message = "Empty response received from API.", 
                Code = "505" 
            };
    }
    #endregion
}
