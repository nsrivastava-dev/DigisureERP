using System.Net;
using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;

//==============================UI@Services===================================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 12 Nov 2026
//============================================================================
namespace DigisureERP.UI.Services.Sales.Master;

// Feature methods for "Sale Advice Approval", partial extension of SalesApiClient.
public partial class SalesApiClient
{
    #region GetSaleAdviceApprovalAsync

    public async Task<List<SaleAdviceApprovalListDto>> GetSaleAdviceApprovalAsync(int? DataPeriod, int? UserID)
        => await _http.GetFromJsonAsync<List<SaleAdviceApprovalListDto>>(
            $"api/sales/activities/sale-advice-approval?DataPeriod={DataPeriod}&UserID={UserID}") ?? new();

    #endregion

    #region GetSaleAdviceApprovalByIdAsync

    public async Task<SaleAdviceApprovalDto?> GetSaleAdviceApprovalByIdAsync(int id)
    {
        var res = await _http.GetAsync($"api/sales/activities/sale-advice-approval/{id}");

        if (res.StatusCode == HttpStatusCode.NotFound)
            return null;

        res.EnsureSuccessStatusCode();

        return await res.Content.ReadFromJsonAsync<SaleAdviceApprovalDto>();
    }

    #endregion

    #region ApproveSaleAdviceAsync

    public async Task<CommonResponse> ApproveSaleAdviceAsync(SaleAdviceApproveDto dto)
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
    public async Task<List<SaleOrderApprovalListDto>> GetSaleOrderApprovalAsync(int? DataPeriod,int? UserID)
      => await _http.GetFromJsonAsync<List<SaleOrderApprovalListDto>>(
          $"api/sales/activities/sale-order-approval?DataPeriod={DataPeriod}&UserID={UserID}") ?? new();

    public async Task<CommonResponse> ApproveSaleOrderAsync(SaleOrderApproveDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/sales/activities/sale-order-approval", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
               ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
    }
}