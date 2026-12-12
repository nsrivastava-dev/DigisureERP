using System.Text;
using DigisureERP.API.Authorization;
using DigisureERP.API.Middleware;
using DigisureERP.API.Services;
using DigisureERP.Application;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Syncfusion.Licensing;

var builder = WebApplication.CreateBuilder(args);
SyncfusionLicenseProvider.RegisterLicense(
    "Ngo9BigBOggjHTQxAR8/V1JHaF5cWWdCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdlWXpecnRTRmRcWENzWUZWYEo="
);

var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
    throw new InvalidOperationException("Jwt:Key is missing or too short.");

var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connStr))
    throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing.");

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("PortalPolicy", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure();

// Named HttpClient for Cane API (no base address – full URL used per request)
builder.Services.AddHttpClient("CaneApi");

// Cane Purchase Import service (calls Cane API + posts JV)
builder.Services.AddScoped<DigisureERP.API.Services.CanePurchaseImportService>();
builder.Services.AddScoped<DigisureERP.API.Services.CaneSocietyCommissionService>();
builder.Services.AddScoped<DigisureERP.API.Services.CaneCouncilService>();
builder.Services.AddScoped<DigisureERP.API.Services.CaneTransporterService>();
builder.Services.AddScoped<DigisureERP.API.Services.CaneLoaderService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddScoped<IAuthorizationHandler, RequiresPermissionAuthorizationHandler>();
builder.Services.AddAuthorization();

// ─── Controllers & Swagger ────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "DigisureERP API", Version = "v1" });

    // ADD THIS PART
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n" +
                      "Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\n" +
                      "Example: \"Bearer abc123\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(15);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        if (ctx.File.Name == "index.html" && ctx.Context.Request.Path == "/")
        {
            ctx.Context.Response.StatusCode = StatusCodes.Status403Forbidden;
            ctx.Context.Response.ContentLength = 0;
            ctx.Context.Response.Body = Stream.Null;
        }
    }
    });
    app.UseRouting();
    app.UseCors("PortalPolicy");
    app.UseSession();
    app.UseAuthentication();
    app.UseMiddleware<UserSessionMiddleware>();
    app.UseMiddleware<SwaggerAuthMiddleware>();
    app.UseAuthorization();
    app.MapControllers();
    app.MapGet("/", context =>
    {
    if (context.Session.TryGetValue("SwaggerAccess", out _))
        context.Response.Redirect("/swagger");
    else
        context.Response.Redirect("/swagger-auth");

    return Task.CompletedTask;
});

app.MapGet("/logout", async context =>
{
    context.Session.Clear();
    context.Response.Cookies.Delete(".AspNetCore.Session");
    context.Response.Redirect("/swagger");
});

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "DigisureERP API");
    options.RoutePrefix = "swagger";
});
app.Run();
