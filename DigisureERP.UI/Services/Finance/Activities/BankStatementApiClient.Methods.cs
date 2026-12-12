using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    #region GetBankStatementPdfAsync
    public async Task<byte[]> GetBankStatementPdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/BankStatement/ReportPdf");
    #endregion

    #region GetBankStatementExcelAsync
    public async Task<byte[]> GetBankStatementExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/BankStatement/ReportExcel");
    #endregion

    #region GetBankStatementsAsync
    public async Task<List<BankStatementDto>> GetBankStatementsAsync()
        => await _http.GetFromJsonAsync<List<BankStatementDto>>("api/Finance/Activities/BankStatement") ?? new();

    #endregion


    #region GetByIdBankStatementAsync
    public async Task<BankStatementDto> GetByIdBankStatementAsync(int bsBank, DateTime bsDate, int bsSrNo)
    {
        var res = await _http.GetAsync($"api/Finance/Activities/BankStatement/{bsBank}/{bsDate:yyyy-MM-dd}/{bsSrNo}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<BankStatementDto>();

        return response ?? new BankStatementDto();
    }
    #endregion

    #region CreateBankStatementAsync

    public async Task<CommonResponse> CreateBankStatementAsync(CreateBankStatementDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/BankStatement", dto);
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

    #region UpdateBankStatementAsync

    public async Task<CommonResponse> UpdateBankStatementAsync(int bsBank, DateTime bsDate, int bsSrNo, UpdateBankStatementDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Activities/BankStatement/{bsBank}/{bsDate:yyyy-MM-dd}/{bsSrNo}", dto);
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

    #region DeleteBankStatementAsync

    public async Task<CommonResponse> DeleteBankStatementAsync(int bsBank, DateTime bsDate, int bsSrNo)
    {
        var res = await _http.DeleteAsync($"api/Finance/Activities/BankStatement/{bsBank}/{bsDate:yyyy-MM-dd}/{bsSrNo}");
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

    #region BulkImportBankStatementAsync

    public async Task<CommonResponse> BulkImportBankStatementAsync(BankStatementBulkImportDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/BankStatement/BulkImport", dto);
        res.EnsureSuccessStatusCode();

        return await res.Content.ReadFromJsonAsync<CommonResponse>()
               ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
    }

    #endregion

}
