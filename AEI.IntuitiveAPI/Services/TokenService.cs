using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using AEI.IntuitiveAPI.Configuration;
using AEI.IntuitiveAPI.Models.Common;

namespace AEI.IntuitiveAPI.Services
{
    public class TokenService
    {
        private readonly HttpClient _httpClient;

        // Cache storage
        private string _accessToken;
        private DateTime _expiryTime;

        public TokenService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetTokenAsync(EnvironmentSettings env)
        {
            // ✅ Check if token is still valid
            if (!string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _expiryTime)
            {
                return _accessToken;
            }

            // ❗ Token expired or not present → get new one
            var requestBody = new Dictionary<string, string>
            {
                { "client_id", env.Client_Id },
                { "client_secret", env.Client_Secret },
                { "scope", env.Scope },
                { "grant_type", env.Grant_Type }
            };

            var response = await _httpClient.PostAsync(
                env.TokenURL,
                new FormUrlEncodedContent(requestBody)
            );

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Token request failed: {response.StatusCode}");
            }

            var json = await response.Content.ReadAsStringAsync();

            var token = JsonSerializer.Deserialize<TokenResponse>(json);

            if (token == null || string.IsNullOrEmpty(token.AccessToken))
            {
                throw new Exception("Invalid token response");
            }

            // ✅ Cache token
            _accessToken = token.AccessToken;

            // ✅ Set expiry (with 60s safety buffer)
            _expiryTime = DateTime.UtcNow.AddSeconds(token.ExpiresIn - 60);

            return _accessToken;
        }
    }
}

