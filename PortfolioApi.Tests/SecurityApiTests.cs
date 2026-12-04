using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using PortfolioApi.DTOs;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PortfolioApi.Data;

namespace PortfolioApi.Tests;

public sealed class SecurityApiTests
    : IClassFixture<PortfolioApiFactory>
{
    private readonly HttpClient _client;
    private readonly PortfolioApiFactory _factory;

    public SecurityApiTests(PortfolioApiFactory factory)
    {
        _factory = factory;
        using var scope = factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        // Veiligheidscontrole.
        Assert.True(context.Database.IsInMemory());

        _client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true
            });
    }

    // CSRF token en cookie controleren.
    [Fact]
    public async Task GetCsrfToken_ReturnsTokenAndCookie()
    {
        // Act
        var response = await _client.GetAsync(
            "/api/security/csrf");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var token = json.RootElement
            .GetProperty("token")
            .GetString();

        Assert.False(string.IsNullOrWhiteSpace(token));

        Assert.True(response.Headers.TryGetValues(
            "Set-Cookie", out var cookies));

        var csrfCookie = Assert.Single(
            cookies!,
            cookie => cookie.StartsWith(
                ".AspNetCore.Antiforgery."));

        Assert.Contains("; httponly", csrfCookie,
            StringComparison.OrdinalIgnoreCase);

        Assert.Contains("; samesite=strict", csrfCookie,
            StringComparison.OrdinalIgnoreCase);
    }

    // Ontbrekend en ongeldig CSRF token testen.
    [Theory]
    [InlineData(null)]
    [InlineData("invalid-token")]
    public async Task Register_InvalidCsrfToken_ReturnsBadRequest(
        string? token)
    {
        // Arrange
        var email = $"test-{Guid.NewGuid():N}@example.com";

        await CsrfTestHelper.GetTokenAsync(_client);

        using var request = new HttpRequestMessage(
            HttpMethod.Post, "/api/auth/register")
        {
            Content = JsonContent.Create(new RegisterRequest
            {
                Email = email,
                Password = "TestPassword123!"
            })
        };

        if (token is not null)
        {
            request.Headers.Add("X-CSRF-TOKEN", token);
        }

        // Act
        using var response = await _client.SendAsync(request);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        using var scope = _factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        var user = await userManager.FindByEmailAsync(email);

        Assert.Null(user);
    }

    // Geldig CSRF token testen.
    [Fact]
    public async Task Register_ValidCsrfToken_ReturnsCreated()
    {
        // Arrange
        var email = $"test-{Guid.NewGuid():N}@example.com";

        using var request = new HttpRequestMessage(
            HttpMethod.Post, "/api/auth/register")
        {
            Content = JsonContent.Create(new RegisterRequest
            {
                Email = email,
                Password = "TestPassword123!"
            })
        };

        using var scope = _factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        try
        {
            // Act
            using var response =
                await CsrfTestHelper.SendAsync(_client, request);

            // Assert
            Assert.Equal(
                HttpStatusCode.Created,
                response.StatusCode);

            Assert.NotNull(
                await userManager.FindByEmailAsync(email));
        }
        finally
        {
            // Cleanup
            var user = await userManager.FindByEmailAsync(email);

            if (user is not null)
            {
                var result = await userManager.DeleteAsync(user);
                Assert.True(result.Succeeded);
            }
        }
    }
}
