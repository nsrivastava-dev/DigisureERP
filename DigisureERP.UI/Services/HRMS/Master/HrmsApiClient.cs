using System.Net.Http.Json;
using DigisureERP.Application.DTOs.HRMS.Master;
//==============================UI@Services@HrmsApiClient=====================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 26 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Module HTTP client for "HRMS" — one instance shared by all HRMS features.
// Register in Program.cs: builder.Services.AddHttpClient<HrmsApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
public partial class HrmsApiClient
{
    private readonly HttpClient _http;
    public HrmsApiClient(HttpClient http) => _http = http;
}