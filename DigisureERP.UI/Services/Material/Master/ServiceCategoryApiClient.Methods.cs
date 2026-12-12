using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "Service Category" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{
    #region GetServiceCategoryPdfAsync    
    public async Task<byte[]> GetServiceCategoryPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/servicecategory/ReportPdf");
    }
    #endregion

    #region GetServiceCategoryExcelAsync    
    public async Task<byte[]> GetServiceCategoryExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/servicecategory/ReportExcel");
    }
    #endregion

    #region GetServiceCategoryLookupAsync
    public async Task<List<ServiceCategoryLookupDto>> GetServiceCategoryLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<ServiceCategoryLookupDto>>("api/material/master/servicecategory/GetLookup")?? new List<ServiceCategoryLookupDto>();
    }
    #endregion

    #region GetServiceCategoryAsync
    public async Task<List<ServiceCategoryDto>> GetServiceCategoryAsync()
        => await _http.GetFromJsonAsync<List<ServiceCategoryDto>>("api/material/master/servicecategory") ?? new();
    #endregion

    #region CreateServiceCategoryAsync

    public async Task<CommonResponse> CreateServiceCategoryAsync(CreateServiceCategoryDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/material/master/servicecategory", dto);
       
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    #endregion

    #region UpdateServiceCategoryAsync
    public async Task<CommonResponse> UpdateServiceCategoryAsync(short id, UpdateServiceCategoryDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/material/master/servicecategory/{id}", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }
    #endregion

    #region DeleteServiceCategoryAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteServiceCategoryAsync(short id)
    {
        var res = await _http.DeleteAsync($"api/material/master/servicecategory/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion



    #region GetByIdGroup
    public async Task<ServiceCategoryDto> GetServiceCategoryByIdAsync(short id)
    {
        var res = await _http.GetAsync($"api/Material/Master/servicecategory/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<ServiceCategoryDto>();

        return response ?? new ServiceCategoryDto();

    }

    #endregion


    #region GetServiceCategoryDetail

    #endregion
}