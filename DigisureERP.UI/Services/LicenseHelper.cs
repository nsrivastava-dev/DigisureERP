using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.IO;
using System.Net;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Net.Http.Json;
using System.Threading;
using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using DigisureERP.UI.Models;


namespace DigisureERP.UI.Services
{
    public class LicenseHelper
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly ILogger<LicenseHelper> _logger;

        public LicenseHelper(IConfiguration configuration, HttpClient httpClient, ILogger<LicenseHelper> logger)
        {
            _configuration = configuration;
            _httpClient = httpClient;
            _logger = logger;
            _httpClient.BaseAddress = new Uri(_configuration.GetValue<string>("DigiAuthURL"));
        }
        public async Task<LicenseResponse> LicenseAsync(string ApiURL)
        {
            LicenseResponse Response = new LicenseResponse();


            LicenseRequest request = new LicenseRequest();
            request.ClientName = _configuration.GetValue<string>("CustomerName");
            request.ModuleName = _configuration.GetValue<string>("ModuleName");

            //string BearerToken = string.Empty;
            string BearerToken = await GetBearerTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", BearerToken);

            string json = JsonConvert.SerializeObject(request);


            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var QResponse = await _httpClient.PostAsync(ApiURL, content);

                if (QResponse.IsSuccessStatusCode)
                {
                    var responseContent = await QResponse.Content.ReadAsStringAsync();
                    Response = JsonConvert.DeserializeObject<LicenseResponse>(responseContent);
                    return Response ?? new LicenseResponse { success = false, message = "Deserialization failed.", code = 999 };
                }
                else
                {
                    string errorMessage = await QResponse.Content.ReadAsStringAsync();
                    //Console.WriteLine($"Error: {response.StatusCode} - {errorMessage}");
                    Response.code = (int)QResponse.StatusCode;
                    Response.success = false;
                    Response.message = $"Error: {QResponse.StatusCode} - {errorMessage}";
                    return Response;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception occurred: {ex.Message}");
                Response.code = 500;
                Response.success = false;
                Response.message = $"Exception: {ex.Message}";
                return Response;
            }
        }

        public async Task<string?> GetConnection()
        {
            var bearerToken = await GetBearerTokenAsync();

            // Add Bearer token to the request headers
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            string json = string.Empty;
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("Api/GetConnectionString?ConnectionKey=CMS", content);

            if (response.IsSuccessStatusCode)
            {
                var res = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(res);

                // Extract the connection string
                var connectionString = apiResponse?.ConnectionString;
                //_connectionStringOptions.CurrentValue.AuthConnection = connectionString;

                return connectionString;
            }

            throw new Exception("Failed to fetch connection string from external API.");
        }

        public async Task<string> GetBearerTokenAsync()
        {
            if (TokenManager.IsTokenExpired())
            {


                var credentials = new
                {
                    username = _configuration.GetValue<string>("User"),
                    password = _configuration.GetValue<string>("Password")
                };

                // Convert credentials object to JSON
                var json = JsonConvert.SerializeObject(credentials);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/Authenticate/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var tokenResponse = JsonConvert.DeserializeObject<TokenResponse>(responseContent);
                    DateTime startTime = DateTime.Now;
                    DateTime endTime = DateTime.Parse(tokenResponse.expiration);

                    // Subtract to get the TimeSpan
                    TimeSpan duration = endTime - startTime;

                    // Get the duration in seconds
                    int expiresIn = (int)duration.TotalSeconds;
                    TokenManager.SetToken(tokenResponse.token, expiresIn);
                    return TokenManager.GetToken();
                }

                throw new Exception("Failed to retrieve Bearer token.");
            }

            return TokenManager.GetToken();
        }
        public static class TokenManager
        {
            private static string _token;
            private static DateTime _expiryTime;

            public static bool IsTokenExpired()
            {
                return DateTime.UtcNow >= _expiryTime;
            }

            public static void SetToken(string token, int expiresIn)
            {
                _token = token;
                _expiryTime = DateTime.UtcNow.AddSeconds(expiresIn);
            }

            public static string GetToken()
            {
                return _token;
            }
        }
        public class ApiResponse
        {
            public string? Message { get; set; }
            public bool Success { get; set; }
            public int Code { get; set; }
            public string? ConnectionString { get; set; }
        }
        public class TokenResponse
        {
            public string? token { get; set; }
            public string? expiration { get; set; } // Duration in seconds
        }

    }
}
