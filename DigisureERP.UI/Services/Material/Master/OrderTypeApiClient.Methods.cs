using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "Department Budget" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{

    #region OrderType
    public async Task<List<Material_OrderTypeDto>> GetOrderTypeAsync()
        => await _http.GetFromJsonAsync<List<Material_OrderTypeDto>>("api/material/master/ordertype") ?? new();
    #endregion

    

    

    


    

    
}