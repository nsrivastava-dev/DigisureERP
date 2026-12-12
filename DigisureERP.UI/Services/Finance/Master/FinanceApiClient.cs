using System.Net.Http.Json;
//==============================UI@Services@ApiClient=========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 09 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;

public partial class FinanceApiClient
{
    private readonly HttpClient _http;
    public FinanceApiClient(HttpClient http) => _http = http;
}