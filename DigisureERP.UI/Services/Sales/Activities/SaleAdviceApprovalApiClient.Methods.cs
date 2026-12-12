using System.Net;
using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;

//==============================UI@Services===================================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 12 Nov 2026
//============================================================================
namespace DigisureERP.UI.Services.Sales.Activities;

public class SaleAdviceApprovalApiClient
{
    private readonly HttpClient _http;

    public SaleAdviceApprovalApiClient(HttpClient http) => _http = http;

    #region GetAllAsync

    public async Task<List<SaleAdviceApprovalListDto>> GetAllAsync()
        => await _http.GetFromJsonAsync<List<SaleAdviceApprovalListDto>>(
            "api/sales/activities/sale-advice-approval") ?? new();

    #endregion

    #region GetByIdAsync

    public async Task<SaleAdviceApprovalDto?> GetByIdAsync(int id)
    {
        var res = await _http.GetAsync($"api/sales/activities/sale-advice-approval/{id}");

        if (res.StatusCode == HttpStatusCode.NotFound)
            return null;

        res.EnsureSuccessStatusCode();

        return await res.Content.ReadFromJsonAsync<SaleAdviceApprovalDto>();
    }

    #endregion

    #region ApproveAsync

    public async Task<CommonResponse> ApproveAsync(SaleAdviceApproveDto dto)
    {
        var res = await _http.PostAsJsonAsync(
            "api/sales/activities/sale-advice-approval", dto);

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
}