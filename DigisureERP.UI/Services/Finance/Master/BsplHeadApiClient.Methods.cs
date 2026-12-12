using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    #region GetBsplHeadsPdfAsync
    public async Task<byte[]> GetBsplHeadsPdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Master/BsplHeads/ReportPdf");
    #endregion

    #region GetBsplHeadsExcelAsync
    public async Task<byte[]> GetBsplHeadsExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Master/BsplHeads/ReportExcel");
    #endregion

    #region GetBsplHeadsAsync
    public async Task<List<BsplHeadDto>> GetBsplHeadsAsync()
        => await _http.GetFromJsonAsync<List<BsplHeadDto>>("api/Finance/Master/BsplHeads") ?? new();
    #endregion

    #region GetByIdBsplHeadsAsync
    public async Task<BsplHeadDto> GetByIdBsplHeadAsync(decimal code)
    {
        var res = await _http.GetAsync($"api/finance/master/BsplHeads/{code}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<BsplHeadDto>();

        return response ?? new BsplHeadDto();
    }
    #endregion

    #region GetBsplHeadByCodeAsync 
    public async Task<BsplHeadDto?> GetBsplHeadByCodeAsync(decimal code)
        => await _http.GetFromJsonAsync<BsplHeadDto>($"api/Finance/Master/BsplHeads/{code}");

    #endregion

    #region CreateBsplHeadAsync

    public async Task<CommonResponse> CreateBsplHeadAsync(CreateBsplHeadDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Master/BsplHeads", dto);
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

    #region UpdateBsplHeadAsync

    public async Task<CommonResponse> UpdateBsplHeadAsync(decimal code, UpdateBsplHeadDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Master/BsplHeads/{code}", dto);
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

    #region DeleteBsplHeadAsync

    public async Task<List<CheckChildRecordsResultDto>> DeleteBsplHeadAsync(decimal code)
    {
        var res = await _http.DeleteAsync($"api/Finance/Master/BsplHeads/{code}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetBsplHeadsLookupAsync
    public async Task<List<BsplHeadLookupDto>> GetBsplHeadsLookupAsync()
        => await _http.GetFromJsonAsync<List<BsplHeadLookupDto>>("api/Finance/Master/BsplHeads/GetLookup") ?? new();

    #endregion
}
