using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;
public partial class FinanceApiClient
{
    #region GetVoucherTypePdfAsync    
    public async Task<byte[]> GetVoucherTypePdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/vouchertype/ReportPdf");
    }
    #endregion

    #region GetVoucherTypeExcelAsync    
    public async Task<byte[]> GetVoucherTypeExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/vouchertype/ReportExcel");
    }
    #endregion

    #region GetVoucherTypeLookupAsync
    public async Task<List<Finance_VoucherTypeLookupDto>> GetVoucherTypeLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Finance_VoucherTypeLookupDto>>("api/finance/master/vouchertype/GetLookup") ?? new List<Finance_VoucherTypeLookupDto>();
    }
    #endregion

    #region GetVoucherTypeAsync
    public async Task<List<Finance_VoucherTypeDto>> GetVoucherTypeAsync()
        => await _http.GetFromJsonAsync<List<Finance_VoucherTypeDto>>("api/finance/master/vouchertype") ?? new();
    #endregion

    #region GetByIdVoucherType
    public async Task<Finance_VoucherTypeDto> GetByIdVoucherAsync(string id)
    {
        var res = await _http.GetAsync($"api/finance/master/vouchertype/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Finance_VoucherTypeDto>();

        return response ?? new Finance_VoucherTypeDto();
    }
    #endregion

    #region CreateVoucherTypeAsync

    public async Task<CommonResponse> CreateVoucherTypeAsync(Finance_CreateVoucherTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/finance/master/vouchertype", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }

    #endregion

    #region UpdateVoucherTypeAsync
    public async Task<CommonResponse> UpdateVoucherTypeAsync(string id, Finance_UpdateVoucherTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/finance/master/vouchertype/{id}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }
    #endregion

    #region DeleteVoucherTypeAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteVoucherTypeAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/finance/master/vouchertype/{id}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>()
            ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetVoucherTypeDetail

    #endregion
}