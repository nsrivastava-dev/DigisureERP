using System.Configuration;
using System.Security.Claims;
using System.Security.Cryptography;
using DigisureERP.Application.DTOs;
using DigisureERP.UI.Models;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers;

public class AuthController : Controller
{
    private readonly DigisureERPApiClient _api;
    private readonly LicenseHelper _licenseHelper;
    private readonly EncryptionService _encryptionService;
    private readonly IConfiguration _configuration;
    public AuthController(DigisureERPApiClient api, LicenseHelper licenseHelper,EncryptionService encryptionService, IConfiguration configuration)
    {
        _api = api;
        _licenseHelper = licenseHelper;
        _encryptionService = encryptionService;
        _configuration = configuration;
    }  

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult> Login(string? returnUrl = null)
    {
        //LicenseResponse response = new LicenseResponse();
        //response = await _licenseHelper.LicenseAsync("/Api/ValidateLicense");
       // if (response.success == false)
        //{
          //  response = await _licenseHelper.LicenseAsync("/Api/GetLicense");
           // if (response.success == false)
          //  {
          //      await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
             //   return View("~/Views/Home/LicenseErrorIndex.cshtml",response);
          //  }
           // else
           // {
             //   response = await _licenseHelper.LicenseAsync("/Api/ValidateLicense");
             //   if (response.success == false)
             //   {
                 //   await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                  //  return View("~/Views/Home/LicenseErrorIndex.cshtml", response);

               // }
              // else
               // {
                 //   if (response.code == 506)
                //    {
                 //       ViewBag.LicenseWarningMessage = response.message;

                 //   }

                   // return View();

               // }
           // }
      //  }
      //  else
       // {
            if (User.Identity?.IsAuthenticated == true)
            {
                // If the cookie is valid but the server session was wiped (app pool
                // recycle / restart), JwtToken is gone → would cause an infinite
                // redirect loop. Sign out the stale cookie so the login page shows.
                if (!string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
                    return RedirectToAction("Index", "Dashboard");

                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        //}
       
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var result = await _api.LoginAsync(new LoginRequestDto
            {
                Email = model.Email,
                Password = model.Password
            });

            if (result == null)
            {
                ModelState.AddModelError("", "Invalid credentials.");
                return View(model);
            }

            HttpContext.Session.SetString("JwtToken", result.Token);
            HttpContext.Session.SetInt32("UserID", result.UserId);
            HttpContext.Session.SetInt32("FinancialYearID", result.FinancialYearId);
            HttpContext.Session.SetString("FinancialYearName", result.FinancialYearName);

            var permissions = await _api.GetMyPermissionsAsync();
            if (permissions != null)
                HttpContext.Session.SetString("UserMenu", JsonHelper.Serialize(permissions));

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, result.FullName),
                new(ClaimTypes.Email, result.Email)
            };

            // One Role claim per assigned role so IsInRole / [Authorize(Roles=…)] work
            // for multi-role users (result.Role is only a comma-joined display string).
            var roleNames = result.Roles is { Count: > 0 }
                ? result.Roles
                : (result.Role ?? string.Empty)
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var roleName in roleNames)
                claims.Add(new Claim(ClaimTypes.Role, roleName));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = false });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Dashboard");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult ForgotPassword() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        try { await _api.ForgotPasswordAsync(request.Email); }
        catch { /* always return success to avoid email enumeration */ }
        return Ok();
    }

    [HttpGet]
    public IActionResult ResetPassword(string token)
    {
        ViewData["Token"] = token;
        return View();
    }

     [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        try
        {
            await _api.ResetPasswordAsync(request.Token, request.NewPassword);
            return Ok();
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();


    [HttpGet]
    public async Task<JsonResult> GetLicense()
    {
        LicenseResponse response = new LicenseResponse();
        response = await _licenseHelper.LicenseAsync("/Api/GetLicense");

        return Json(response);
    }


    [HttpGet]
    public IActionResult PasswordResetRequest()
    {
        return View(new PasswordResetRequestViewModel());
    }
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PasswordResetRequest(
    PasswordResetRequestViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var result = await _api.CreatePasswordResetRequestAsync(new CreatePasswordResetRequestDto
            {
                Username = model.Username,
                Passsword = model.NewPassword
            });

            if (result == null)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to process password reset request.");

                return View(model);
            }

            if (!result.Success)
            {
                ModelState.AddModelError(
                    "",
                    result.Message ?? "Password reset request failed.");

                return View(model);
            }

            TempData["SuccessMessage"] =
                result.Message ?? "Password reset request submitted successfully.";

            return RedirectToAction(nameof(PasswordResetRequest));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ConsumeResetPasswordLink(string token)
    {
        var model = new PasswordResetLinkResultViewModel();

        if (string.IsNullOrWhiteSpace(token))
        {
            model.Success = false;
            model.Message = "This password reset link is invalid or incomplete.";
            return View("PasswordResetResult", model);
        }

        try
        {
            // Decrypt token
            var decryptedValue = _encryptionService.Decrypt(token);

            if (!int.TryParse(decryptedValue, out var requestId))
            {
                model.Success = false;
                model.Message = "This password reset request is invalid.";
                return View("PasswordResetResult", model);
            }

            // Call API
            var response = await _api.ConsumePasswordResetRequestAsync(requestId);

            if (response == null)
            {
                model.Success = false;
                model.Message = "Unable to process the password reset request.";
                return View("PasswordResetResult", model);
            }

            model.Success = response.Success;
            model.Message = response.Message ??
                            "Password reset request processed.";

            return View("PasswordResetResult", model);
        }
        catch
        {
            model.Success = false;
            model.Message =
                "This password reset link is invalid or has expired.";

            return View("PasswordResetResult", model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCustomPlugIn()
    {
        try
        {
            var token = HttpContext.Session.GetString("JwtToken");
            var userID = HttpContext.Session.GetInt32("UserID");
            var shortToken = GenerateShortToken();

            if (string.IsNullOrEmpty(token) || userID == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            var result = await _api.CreateCustomPlugInRequestAsync(
                new CreateCustomPlugInRequestDto
                {
                    Token = shortToken,
                    UserID = userID.Value
                });

            // Get Custom Plugin Base URL
            var baseUrl = _configuration["CustomPlugIn"];

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                throw new Exception("Custom Plugin URL is not configured.");
            }

            // Append JWT Token
            var separator = baseUrl.Contains("?") ? "&" : "?";

            var customPluginUrl = baseUrl
                + separator
                + "token="
                + Uri.EscapeDataString(shortToken);

            return Json(new
            {
                success = true,
                message = result?.Message ?? "Custom Plugin request created successfully.",
                baseUrl = baseUrl,
                token = shortToken
            });
        }
        catch (Exception ex)
        {
            return Json(new
            {
                success = false,
                message = ex.Message ?? "Custom Plugin creation failed."
            });
        }
    }

    private static string GenerateShortToken()
    {
        const string chars =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        var bytes = RandomNumberGenerator.GetBytes(30);

        return new string(bytes.Select(b => chars[b % chars.Length]).ToArray());
    }
}
public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Token, string NewPassword);