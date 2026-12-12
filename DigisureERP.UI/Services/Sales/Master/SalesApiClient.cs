using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Sales.Master;


//==============================UI@Services@ApiClient=========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.Sales.Master;
// Module HTTP client for "Sales" — one instance shared by all Sales features.
// Register in Program.cs: builder.Services.AddHttpClient<SalesApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
public partial class SalesApiClient
{
    private readonly HttpClient _http;
    public SalesApiClient(HttpClient http) => _http = http;
}