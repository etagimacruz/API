using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AEI.IntuitiveAPI.Configuration;

namespace AEI.IntuitiveAPI.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly TokenService _tokenService;

        public ApiService(HttpClient httpClient, TokenService tokenService)
        {
            _httpClient = httpClient;
            _tokenService = tokenService;
        }

        // ✅ GET
        public async Task<T> GetAsync<T>(EnvironmentSettings env, string endpoint)
        {
            var token = await _tokenService.GetTokenAsync(env);

            var request = new HttpRequestMessage(
                HttpMethod.Get,
                env.ApiBaseURL + endpoint
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"GET failed: {response.StatusCode}");
            }

            var json = await response.Content.ReadAsStringAsync();

            //return JsonSerializer.Deserialize<T>(json);



            Console.WriteLine("RAW JSON:");
            Console.WriteLine(json);

            var obj = JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Console.WriteLine("DESERIALIZED:");
            Console.WriteLine(JsonSerializer.Serialize(obj));

            return obj;



        }

        // ✅ POST
        public async Task<TResponse> PostAsync<TRequest, TResponse>(
            EnvironmentSettings env,
            string endpoint,
            TRequest data)
        {
            var token = await _tokenService.GetTokenAsync(env);

            //var jsonContent = JsonSerializer.Serialize(data);
            var jsonContent = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            });

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                env.ApiBaseURL + endpoint
            )
            {
                Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
            };


            Console.WriteLine("POST URL:");
            Console.WriteLine(env.ApiBaseURL + endpoint);


            Console.WriteLine("POST BODY:");
            Console.WriteLine(jsonContent);

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                //throw new Exception($"POST failed: {response.StatusCode}");

                var errorContent = await response.Content.ReadAsStringAsync();

                throw new Exception($"POST failed: {response.StatusCode}\n{errorContent}");

            }

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<TResponse>(json);

            //var wrapper = JsonSerializer.Deserialize<AEI.IntuitiveAPI.Models.ApiResponse<TResponse>>(json);

            //return wrapper.Members;

        }


        public async Task<TResponse> PutAsync<TRequest, TResponse>(
    EnvironmentSettings env,
    string endpoint,
    TRequest data)
        {
            var token = await _tokenService.GetTokenAsync(env);

            var jsonContent = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            });

            var request = new HttpRequestMessage(
                HttpMethod.Put,
                env.ApiBaseURL + endpoint
            )
            {
                Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
            };

            Console.WriteLine("PUT URL:");
            Console.WriteLine(env.ApiBaseURL + endpoint);

            Console.WriteLine("PUT BODY:");
            Console.WriteLine(jsonContent);

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();

                throw new Exception($"PUT failed: {response.StatusCode}\n{errorContent}");
            }

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<TResponse>(json);
        }


    }
}
