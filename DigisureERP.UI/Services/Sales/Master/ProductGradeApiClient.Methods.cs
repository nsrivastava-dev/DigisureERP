using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.Sales.Master;
// Feature methods for "Product Grade" — partial extension of SalesApiClient.
public partial class SalesApiClient
{
    #region GetProductGradeAsync
    public async Task<List<Sales_ProductGradeDto>> GetProductGradeAsync()
        => await _http.GetFromJsonAsync<List<Sales_ProductGradeDto>>("api/sales/master/productgrade") ?? new();
    #endregion

    #region CreateProductGradeAsync

    public async Task<CommonResponse> CreateProductGradeAsync(Sales_CreateProductGradeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/sales/master/productgrade", dto);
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

    #region UpdateProductGradeAsync
    public async Task<CommonResponse> UpdateProductGradeAsync(byte pgCode, byte pgGrade, Sales_UpdateProductGradeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/sales/master/productgrade/{pgCode}/{pgGrade}", dto);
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

    #region DeleteProductGradeAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteProductGradeAsync(byte pgCode, byte pgGrade)
    {
        var res = await _http.DeleteAsync($"api/sales/master/productgrade/{pgCode}/{pgGrade}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetProductGradeDetail

    #endregion
}