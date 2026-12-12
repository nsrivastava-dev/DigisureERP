using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "Supplier" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{
    #region GetSupplierPdfAsync    
    public async Task<byte[]> GetSupplierPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/supplier/ReportPdf");
    }
    #endregion

    #region GetSupplierExcelAsync    
    public async Task<byte[]> GetSupplierExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/supplier/ReportExcel");
    }
    #endregion

    #region GetSupplierLookupAsync
    public async Task<List<Material_SupplierLookupDto>> GetSupplierLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Material_SupplierLookupDto>>("api/material/master/supplier/GetLookup")?? new List<Material_SupplierLookupDto>();
    }
    #endregion

    #region GetSupplierAsync
    public async Task<List<Material_SupplierDto>> GetSupplierAsync()
        => await _http.GetFromJsonAsync<List<Material_SupplierDto>>("api/material/master/supplier") ?? new();
    #endregion

    #region CreateSupplierAsync

    public async Task<CommonResponse> CreateSupplierAsync(Material_CreateSupplierDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/material/master/supplier", dto);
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

    #region UpdateSupplierAsync
    public async Task<CommonResponse> UpdateSupplierAsync(string id, Material_UpdateSupplierDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/material/master/supplier/{id}", dto);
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

    #region DeleteSupplierAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteSupplierAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/material/master/supplier/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion


    #region GetByIdGroup
    public async Task<Material_SupplierDto> GetSupplierByIdAsync(string id)
    {
        var res = await _http.GetAsync($"api/Material/Master/supplier/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Material_SupplierDto>();

        return response ?? new Material_SupplierDto();

    }

    #endregion


    #region GetSupplierDetail

    #endregion
}