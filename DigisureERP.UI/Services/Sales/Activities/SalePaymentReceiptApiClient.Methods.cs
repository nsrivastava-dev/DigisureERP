using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.WebUtilities;
using System.Net;
using System.Net.Http.Json;

//==============================UI@Services===================================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 13 Oct 2026
//============================================================================
namespace DigisureERP.UI.Services.Sales.Master;

// Feature methods for "Payment Receipt" — partial extension of SalesApiClient.
public partial class SalesApiClient
{
    private const string PaymentReceiptUrl = "api/sales/activities/payment-receipt";

    #region GetSalePaymentReceiptAsync

    public async Task<List<SalePaymentReceiptListDto>> GetSalePaymentReceiptAsync(
        SalePaymentReceiptFilterDto? filter = null)
    {
        var query = new Dictionary<string, string?>();

        if (filter != null)
        {
            if (filter.DataPeriod.HasValue) query["dataPeriod"] = filter.DataPeriod.Value.ToString();
            if (filter.FromDate.HasValue) query["fromDate"] = filter.FromDate.Value.ToString("yyyy-MM-dd");
            if (filter.ToDate.HasValue) query["toDate"] = filter.ToDate.Value.ToString("yyyy-MM-dd");
            if (filter.PartyFrom.HasValue) query["partyFrom"] = filter.PartyFrom.Value.ToString();
            if (filter.PartyTo.HasValue) query["partyTo"] = filter.PartyTo.Value.ToString();
            if (filter.NumberFrom.HasValue) query["numberFrom"] = filter.NumberFrom.Value.ToString();
            if (filter.NumberTo.HasValue) query["numberTo"] = filter.NumberTo.Value.ToString();
            if (filter.AdvNo.HasValue) query["advNo"] = filter.AdvNo.Value.ToString();
        }

        var url = QueryHelpers.AddQueryString(PaymentReceiptUrl, query);

        return await _http.GetFromJsonAsync<List<SalePaymentReceiptListDto>>(url) ?? new();
    }

    #endregion


    #region GetSalePaymentReceiptByIdAsync
    public async Task<SalePaymentReceiptDto?> GetSalePaymentReceiptByIdAsync(
        short dataPeriod,
        int number)
    {
        var res = await _http.GetAsync($"{PaymentReceiptUrl}/{dataPeriod}/{number}");

        if (res.StatusCode == HttpStatusCode.NotFound)
            return null;

        res.EnsureSuccessStatusCode();

        return await res.Content.ReadFromJsonAsync<SalePaymentReceiptDto>();
    }

    #endregion


    #region GetNextSalePaymentReceiptNumberAsync

    // Sirf display ke liye. Asli number Insert SP lock ke saath generate karta hai.
    public async Task<int> GetNextSalePaymentReceiptNumberAsync(short dataPeriod)
    {
        var res = await _http.GetFromJsonAsync<SalePaymentReceiptNextNumberResponse>(
            $"{PaymentReceiptUrl}/next-number?dataPeriod={dataPeriod}");

        return res?.NextNumber ?? throw new InvalidOperationException(
            "Next Payment Receipt number not received from API.");
    }

    private sealed class SalePaymentReceiptNextNumberResponse
    {
        public int NextNumber { get; set; }
    }

    #endregion


    #region CreateSalePaymentReceiptAsync

    public async Task<CommonResponse> CreateSalePaymentReceiptAsync(
        SalePaymentReceiptCreateDto dto)
    {
        var res = await _http.PostAsJsonAsync(PaymentReceiptUrl, dto);

        return await ReadPaymentReceiptResponseAsync(res);
    }

    #endregion


    #region UpdateSalePaymentReceiptAsync

    public async Task<CommonResponse> UpdateSalePaymentReceiptAsync(
        short dataPeriod,
        int number,
        SalePaymentReceiptUpdateDto dto)
    {
        var res = await _http.PostAsJsonAsync(
            $"{PaymentReceiptUrl}/{dataPeriod}/{number}", dto);

        return await ReadPaymentReceiptResponseAsync(res);
    }

    #endregion


    #region DeleteSalePaymentReceiptAsync

    public async Task<CommonResponse> DeleteSalePaymentReceiptAsync(
        short dataPeriod,
        int number)
    {
        var res = await _http.DeleteAsync($"{PaymentReceiptUrl}/{dataPeriod}/{number}");

        return await ReadPaymentReceiptResponseAsync(res);
    }

    #endregion

    //#region GetSalePaymentReceiptAdviceInfoAsync

    //public async Task<SalePaymentReceiptAdviceInfoDto?> GetSalePaymentReceiptAdviceInfoAsync(int adviceNo)
    //{
    //    var res = await _http.GetAsync($"{PaymentReceiptUrl}/advice-info?adviceNo={adviceNo}");

    //    if (res.StatusCode == HttpStatusCode.NotFound)
    //        return null;

    //    res.EnsureSuccessStatusCode();

    //    return await res.Content.ReadFromJsonAsync<SalePaymentReceiptAdviceInfoDto>();
    //}

    //#endregion

    #region Helper

    private static async Task<CommonResponse> ReadPaymentReceiptResponseAsync(
        HttpResponseMessage res)
    {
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

    #region CheckVoucherDetailForPaymentReceipt
    public async Task<CheckVoucherDetailForPaymentReceiptDto?> CheckVoucherDetailForPaymentReceipt(int VoucherDataPeriod, string VoucherType, int VoucherNumber, int VoucherSerialNumber)
    {
        var res = await _http.GetAsync($"{PaymentReceiptUrl}/{VoucherDataPeriod}/{VoucherType}/{VoucherNumber}/{VoucherSerialNumber}");

        if (res.StatusCode == HttpStatusCode.NotFound)
            return null;

        res.EnsureSuccessStatusCode();

        return await res.Content.ReadFromJsonAsync<CheckVoucherDetailForPaymentReceiptDto>();
    }

    #endregion
}
