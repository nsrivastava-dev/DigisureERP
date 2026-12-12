using DigisureERP.ReportRenderer;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using DigisureERP.UI.Services.Finance.Master;
using DigisureERP.UI.Services.HRMS.Master;
using DigisureERP.UI.Services.Material.Master;
using DigisureERP.UI.Services.Sales.Master;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Syncfusion.Licensing;

var builder = WebApplication.CreateBuilder(args);

//SyncfusionLicenseProvider.RegisterLicense(builder.Configuration["Syncfusion:LicenseKey"] ?? string.Empty);
var key = builder.Configuration["Syncfusion:LicenseKey"];
if (string.IsNullOrWhiteSpace(key))
{
    throw new Exception("Syncfusion License Missing");
}
SyncfusionLicenseProvider.RegisterLicense(key);

var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("ApiBaseUrl is not configured.");

builder.Services.AddHttpContextAccessor();
builder.Services.AddDataProtection();

builder.Services.AddScoped<EncryptionService>();
builder.Services.AddScoped<DigisureERP.UI.Services.Print_Helpers.ViewRenderService>();
builder.Services.AddTransient<BearerTokenHandler>();
builder.Services.AddScoped<DefinationHelper>();
builder.Services.AddHttpClient<DigisureERPApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.Timeout = TimeSpan.FromMinutes(30);
})
.AddHttpMessageHandler<BearerTokenHandler>();

builder.Services.AddHttpClient<MaterialApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.Timeout = TimeSpan.FromMinutes(30);
})
.AddHttpMessageHandler<BearerTokenHandler>();

//============== ADDED BY YOGRAJ VERMA DATED : 26 JUNE 2026 ======================== START OF CODE
builder.Services.AddHttpClient<HrmsApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddHttpMessageHandler<BearerTokenHandler>();
//============== ADDED BY YOGRAJ VERMA DATED : 26 JUNE 2026 ======================== END OF CODE

//============== ADDED BY YOGRAJ VERMA DATED : 29 JUNE 2026 ======================== START OF CODE
builder.Services.AddHttpClient<SalesApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddHttpMessageHandler<BearerTokenHandler>();
//============== ADDED BY YOGRAJ VERMA DATED : 29 JUNE 2026 ======================== END OF CODE

//============== ADDED BY YOGRAJ VERMA DATED : 09 JULY 2026 ======================== START OF CODE
builder.Services.AddHttpClient<FinanceApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.Timeout = TimeSpan.FromSeconds(300);
})
.AddHttpMessageHandler<BearerTokenHandler>();
//============== ADDED BY YOGRAJ VERMA DATED : 09 JULY 2026 ======================== END OF CODE


builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";

        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        // Automatically validate session whenever authentication cookie is validated.
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = async context =>
            {
                var httpContext = context.HttpContext;

                var jwtToken = httpContext.Session.GetString("JwtToken");

                if (string.IsNullOrWhiteSpace(jwtToken))
                {
                    // Invalidate the current authentication principal
                    context.RejectPrincipal();

                    // Remove the authentication cookie
                    await httpContext.SignOutAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme);
                }
            }
        };
    });


builder.Services.AddScoped<PermissionContext>();
builder.Services.AddScoped<SyncfusionLicenseFilter>();
builder.Services.AddScoped<RequireJwtSessionFilter>();
builder.Services.AddScoped<PermissionAccessFilter>();
builder.Services.AddScoped<LicenseHelper>();
builder.Services.AddScoped<ApiUnauthorizedFilter>();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.AddService<ApiUnauthorizedFilter>();
    options.Filters.AddService<SyncfusionLicenseFilter>();
    options.Filters.AddService<RequireJwtSessionFilter>();
    options.Filters.AddService<PermissionAccessFilter>();
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.AddReportRenderer();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Dashboard}/{action=Index}/{id?}");
app.Run();
