using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Material.Master;
//==============================UI@Services@ApiClient=========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Module HTTP client for "Material" — one instance shared by all Material features.
// Register in Program.cs: builder.Services.AddHttpClient<MaterialApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
public partial class MaterialApiClient
{
    private readonly HttpClient _http;
    public MaterialApiClient(HttpClient http) => _http = http;
}