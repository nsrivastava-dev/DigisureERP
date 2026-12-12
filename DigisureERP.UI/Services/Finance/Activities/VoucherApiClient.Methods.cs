using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    #region Get Voucher pdf 
    public async Task<byte[]> GetVoucherPdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/Voucher/ReportPdf");

    #endregion

    #region Get Voucher excel

    public async Task<byte[]> GetVoucherExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/Voucher/ReportExcel");

    #endregion

    #region Get Vouchers
    public async Task<List<VoucherDto>> GetVouchersAsync()
        => await _http.GetFromJsonAsync<List<VoucherDto>>("api/Finance/Activities/Voucher") ?? new();

    #endregion

    #region GetByIdVoucherAsync
    public async Task<VoucherDto> GetByIdVoucherAsync(short dataPeriod, string type, int number)
    {
        var res = await _http.GetAsync($"api/Finance/Activities/Voucher/{dataPeriod}/{type}/{number}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<VoucherDto>();

        return response ?? new VoucherDto();
    }
    #endregion


    #region Create Voucher
    public async Task<CommonResponse> CreateVoucherAsync(CreateVoucherDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/Voucher", dto);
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

    #region  Update Voucher
    public async Task<CommonResponse> UpdateVoucherAsync(short dataPeriod, string type, int number, UpdateVoucherDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Activities/Voucher/{dataPeriod}/{type}/{number}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
    }

    #endregion

    #region Delete Voucher

    public async Task<CommonResponse> DeleteVoucherAsync(short dataPeriod, string type, int number)
    {
        var res = await _http.DeleteAsync($"api/Finance/Activities/Voucher/{dataPeriod}/{type}/{number}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
    }

    #endregion

    #region Get Voucher Detail Pdf
    public async Task<byte[]> GetVoucherDetailPdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/VoucherDetail/ReportPdf");

    #endregion

    #region Get Voucher Detail Excel
    public async Task<byte[]> GetVoucherDetailExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/VoucherDetail/ReportExcel");

    #endregion

    #region Get Voucher Detail
    public async Task<List<VoucherDetailDto>> GetVoucherDetailsAsync()
        => await _http.GetFromJsonAsync<List<VoucherDetailDto>>("api/Finance/Activities/VoucherDetail") ?? new();
    #endregion

    #region GetByIdVoucherDetailAsync
    public async Task<VoucherDetailDto> GetByIdVoucherDetailAsync(short dataPeriod, string type, int number, int srNo)
    {
        var res = await _http.GetAsync($"api/Finance/Activities/VoucherDetail/{dataPeriod}/{type}/{number}/{srNo}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<VoucherDetailDto>();

        return response ?? new VoucherDetailDto();
    }
    #endregion

    #region Create Voucher Detail
    public async Task<CommonResponse> CreateVoucherDetailAsync(CreateVoucherDetailDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/VoucherDetail", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
    }

    #endregion

    #region Update Voucher Detail

    public async Task<CommonResponse> UpdateVoucherDetailAsync(short dataPeriod, string type, int number, int srNo, UpdateVoucherDetailDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Activities/VoucherDetail/{dataPeriod}/{type}/{number}/{srNo}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
    }

    #endregion

    #region Delete Voucher Detail 
    public async Task<CommonResponse> DeleteVoucherDetailAsync(short dataPeriod, string type, int number, int srNo)
    {
        var res = await _http.DeleteAsync($"api/Finance/Activities/VoucherDetail/{dataPeriod}/{type}/{number}/{srNo}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
    }
    #endregion
}
