using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
using Syncfusion.XlsIO.Implementation;
//==============================UI@Services===================================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 27 Aug 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "budget Entry" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{

    #region GetIndentsForEnquiryAsync
    public async Task<List<Material_GetIndentForEnquiry>> GetIndentsForEnquiryAsync(bool ShowEnquiryGenerated = false)
    {
        var res = await _http.GetFromJsonAsync<List<Material_GetIndentForEnquiry>>(
            $"api/MATERIAL/Activity/Enquiry/GetIndentsForEnquiry?ShowEnquiryGenerated={ShowEnquiryGenerated.ToString().ToLower()}"
        ) ?? new();
        return res;
    }

    #endregion

    #region GetIndentDetailForEnquiryAsync
    public async Task<List<Material_GetIndentDetailForEnquiry>> GetIndentDetailForEnquiryAsync(int DataPeriod, int IndentNo)
    {
        var res = await _http.GetFromJsonAsync<List<Material_GetIndentDetailForEnquiry>>($"api/MATERIAL/Activity/Enquiry/GetIndentDetailForEnquiry?DataPeriod={DataPeriod}&IndentNo={IndentNo}") ?? new();
        return res;
    }

    #endregion

    #region CreateQualityAsync

    public async Task<CommonResponseForEnquiry> CreateEnquiryAsync(Material_CreateEnquiryDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/MATERIAL/Activity/enquiry", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponseForEnquiry>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponseForEnquiry
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    #endregion

    #region GetEnquiryAsync
    public async Task<List<Material_GetAllEnquiryDto>> GetEnquiryAsync(int? DataPeriod)
    {
        var res = await _http.GetFromJsonAsync<List<Material_GetAllEnquiryDto>>($"api/MATERIAL/Activity/enquiry/GetAllEnquiry?DataPeriod={DataPeriod}") ?? new();
        return res;
    }

    #endregion

    #region GetEnquiredSuppliersAsync
    public async Task<List<Material_EnquiredSupplier>> GetEnquiredSuppliersAsync(int IndentNo, int IndentDataPeriod)
    {
        return await _http.GetFromJsonAsync<List<Material_EnquiredSupplier>>(
            $"api/MATERIAL/Activity/Enquiry/GetEnquiredSuppliers?IndentNo={IndentNo}&IndentDataPeriod={IndentDataPeriod}") ?? new();
    }
    #endregion
}