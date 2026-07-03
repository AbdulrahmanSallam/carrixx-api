using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Carrixx.Contracts.Authentication;

namespace Carrixx.Api.Tests.TestHelpers;

public static class ApiTestUtils
{
    public static StringContent ToJsonContent<T>(T request)
    {
        var json = JsonSerializer.Serialize(request);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    public static async Task<T?> ReadResponseAsync<T>(HttpResponseMessage response)
    {
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public static async Task<string> GetAuthTokenAsync(HttpClient client, string email, string password)
    {
        var loginRequest = new LoginRequest(email, password);
        var response = await client.PostAsync("/api/auth/login", ToJsonContent(loginRequest));
        response.EnsureSuccessStatusCode();
        var authResponse = await ReadResponseAsync<AuthResponse>(response);
        return authResponse!.AccessToken;
    }
}