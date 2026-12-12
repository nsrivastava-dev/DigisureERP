using System.Net.Http.Json;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    private readonly HttpClient _http;

    public DigisureERPApiClient(HttpClient http) => _http = http;

    // ── Auth ──

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", dto);
        if (!response.IsSuccessStatusCode) throw await ApiException(response);
        return await response.Content.ReadFromJsonAsync<LoginResponseDto>();
    }

    public Task<UserPermissionsDto?> GetMyPermissionsAsync()
        => _http.GetFromJsonAsync<UserPermissionsDto>("api/user/my-permissions");

      public async Task ForgotPasswordAsync(string email)
    {
        var r = await _http.PostAsJsonAsync("api/auth/forgot-password", new { email });
        if (!r.IsSuccessStatusCode) throw await ApiException(r);
    }

    public async Task ResetPasswordAsync(string token, string newPassword)
    {
        var r = await _http.PostAsJsonAsync("api/auth/reset-password", new { token, newPassword });
        if (!r.IsSuccessStatusCode) throw await ApiException(r);
    }


    // ── Users ──

    public Task<List<UserDto>?> GetUsersAsync()
        => _http.GetFromJsonAsync<List<UserDto>>("api/users");
    public Task<List<DataPeriodDto>?> GetDataPeriodAsync()
        => _http.GetFromJsonAsync<List<DataPeriodDto>>("api/users/data-periods");
    public Task<List<FinancialYearResponse>?> GetFinancialYearListAsync()
        => _http.GetFromJsonAsync<List<FinancialYearResponse>>("api/users/financial-year-list");

    public async Task<UserDto?> CreateUserAsync(CreateUserDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/users", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDto>();
    }

    public async Task UpdateUserAsync(int id, UpdateUserDto dto)
    {
        var response = await _http.PostAsJsonAsync($"api/users/{id}", dto);
        response.EnsureSuccessStatusCode();
    }

    public Task<UserPermissionDto?> GetUserPermissionsByIdAsync(int userId)
        => _http.GetFromJsonAsync<UserPermissionDto>($"api/users/{userId}/permissions");

    public async Task SetUserPermissionsAsync(int userId, SetRolePermissionsDto dto)
    {
        var response = await _http.PostAsJsonAsync($"api/users/{userId}/permissions", dto);
        response.EnsureSuccessStatusCode();
    }

    // ── Roles ──

    public Task<List<RoleDto>?> GetRolesAsync()
        => _http.GetFromJsonAsync<List<RoleDto>>("api/roles");

    public async Task<RoleDto?> CreateRoleAsync(CreateRoleDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/roles", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<RoleDto>();
    }

    public async Task UpdateRoleAsync(int id, UpdateRoleDto dto)
    {
        var response = await _http.PostAsJsonAsync($"api/roles/{id}", dto);
        response.EnsureSuccessStatusCode();
    }

    public Task<List<PermissionDto>?> GetAllPermissionsAsync()
        => _http.GetFromJsonAsync<List<PermissionDto>>("api/roles/permissions");

    public Task<RolePermissionDto?> GetRolePermissionsByIdAsync(int roleId)
        => _http.GetFromJsonAsync<RolePermissionDto>($"api/roles/{roleId}/permissions");

    public async Task SetRolePermissionsAsync(int roleId, SetRolePermissionsDto dto)
    {
        var response = await _http.PostAsJsonAsync($"api/roles/{roleId}/permissions", dto);
        response.EnsureSuccessStatusCode();
    }

    // ── Email Templates ──

    public Task<List<EmailTemplateDto>?> GetEmailTemplatesAsync()
        => _http.GetFromJsonAsync<List<EmailTemplateDto>>("api/email-templates");

    public Task<EmailTemplateDto?> GetEmailTemplateAsync(string key)
        => _http.GetFromJsonAsync<EmailTemplateDto>($"api/email-templates/{key}");

    public async Task UpdateEmailTemplateAsync(string key, UpdateEmailTemplateDto dto)
    {
        var response = await _http.PostAsJsonAsync($"api/email-templates/{key}", dto);
        response.EnsureSuccessStatusCode();
    }

    public async Task SendTestEmailAsync(string toEmail, string templateKey)
    {
        var url = $"api/email-templates/test?toEmail={Uri.EscapeDataString(toEmail)}&templateKey={Uri.EscapeDataString(templateKey)}";
        var response = await _http.PostAsync(url, null);
        response.EnsureSuccessStatusCode();
    }

    // ── Audit Log ──

    public async Task<PagedResult<AuditLogDto>?> GetAuditLogsAsync(AuditLogQueryDto query)
    {
        var parts = new List<string> { $"page={query.Page}", $"pageSize={query.PageSize}" };
        query.TableNames?.ForEach(t => parts.Add($"tableNames={Uri.EscapeDataString(t)}"));
        query.Actions?.ForEach(a    => parts.Add($"actions={Uri.EscapeDataString(a)}"));
        query.UserNames?.ForEach(u  => parts.Add($"userNames={Uri.EscapeDataString(u)}"));
        if (query.FromDate.HasValue) parts.Add($"fromDate={query.FromDate:yyyy-MM-dd}");
        if (query.ToDate.HasValue)   parts.Add($"toDate={query.ToDate:yyyy-MM-dd}");
        var response = await _http.GetAsync($"api/audit-log?{string.Join("&", parts)}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PagedResult<AuditLogDto>>();
    }

    public Task<List<AuditLogDetailDto>?> GetAuditLogDetailsAsync(long auditLogId)
        => _http.GetFromJsonAsync<List<AuditLogDetailDto>>($"api/audit-log/{auditLogId}/details");

    public Task<List<string>?> GetAuditTableNamesAsync()
        => _http.GetFromJsonAsync<List<string>>("api/audit-log/tables");

    public Task<List<string>?> GetAuditUserNamesAsync()
        => _http.GetFromJsonAsync<List<string>>("api/audit-log/users");

    // ── Greetings ──

    public Task<List<GreetingDto>?> GetGreetingsAsync()
        => _http.GetFromJsonAsync<List<GreetingDto>>("api/greetings");

    public async Task<GreetingDto?> CreateGreetingAsync(CreateGreetingDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/greetings", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<GreetingDto>();
    }
     private static async Task<Exception> ApiException(HttpResponseMessage r)
    {
        string msg;
        try
        {
            var body = await r.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
            msg = body.TryGetProperty("error", out var e) ? (e.GetString() ?? r.ReasonPhrase ?? "Error") : (r.ReasonPhrase ?? "Error");
        }
        catch { msg = r.ReasonPhrase ?? "API error"; }
        return new InvalidOperationException(msg);
    }

    #region AccountList
    public async Task<List<Report_AccountMasterListDto>?> GetAccountListReportAsync(Request_Report_AccountMasterListDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/report/AccountMasterListReport", dto);

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<Report_AccountMasterListDto>>();
    }
    #endregion

    #region TrialBalance
    public async Task<List<Report_TrialBalanceDto>?> GetTrialBalanceReportAsync(Request_Report_TrialBalanceDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/report/TrialBalanceReport", dto);

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<Report_TrialBalanceDto>>();
    }
    #endregion

    public async Task<CommonResponse> CreatePasswordResetRequestAsync(CreatePasswordResetRequestDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/auth/CreatePasswordResetRequest", dto);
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
    public async Task<CommonResponse> CreateCustomPlugInRequestAsync(CreateCustomPlugInRequestDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/auth/CreateCustomPlugIn", dto);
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
    public async Task<CommonResponse> ConsumePasswordResetRequestAsync(int requestId)
    {
        var url = $"api/auth/ConsumePasswordResetRequest?requestId={requestId}";

        var response = await _http.PostAsync(url, null);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<CommonResponse>();

        return result ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    public async Task<CommonResponse> SendResetPasswordLinkRequestAsync(SendPasswordResetLinkRequestDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/auth/SendPasswordResetLink", dto);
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

    public Task<List<PasswordResetRequestDto>?> GetPasswordResetRequestAsync()
       => _http.GetFromJsonAsync<List<PasswordResetRequestDto>>("api/users/PasswordResetRequest");
}
