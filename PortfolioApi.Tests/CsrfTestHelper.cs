using System.Net;
using System.Text.Json;

namespace PortfolioApi.Tests;

internal static class CsrfTestHelper
{
    // CSRF-token ophalen.
    public static async Task<string> GetTokenAsync(
        HttpClient client)
    {
        using var response = await client.GetAsync(
            "/api/security/csrf");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var token = json.RootElement
            .GetProperty("token")
            .GetString();

        Assert.False(string.IsNullOrWhiteSpace(token));

        return token!;
    }

    // CSRF-token aan het schrijfverzoek toevoegen.
    public static async Task<HttpResponseMessage> SendAsync(
        HttpClient client,
        HttpRequestMessage request)
    {
        var token = await GetTokenAsync(client);

        request.Headers.Add("X-CSRF-TOKEN", token);

        return await client.SendAsync(request);
    }
}
