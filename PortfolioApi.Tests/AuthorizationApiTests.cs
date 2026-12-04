
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PortfolioApi.Data;
using PortfolioApi.DTOs;

namespace PortfolioApi.Tests;

public sealed class AuthorizationApiTests
    : IClassFixture<PortfolioApiFactory>
{
    private readonly PortfolioApiFactory _factory;
    private readonly HttpClient _client;

    private const string TestPassword = "TestPassword123!";

    public AuthorizationApiTests(PortfolioApiFactory factory)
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

    // Zonder aanmelding 401
    [Theory]
    [InlineData("POST", "/api/projects")]
    [InlineData("PUT", "/api/projects/1")]
    [InlineData("DELETE", "/api/projects/1")]
    [InlineData("POST", "/api/blogposts")]
    [InlineData("PUT", "/api/blogposts/1")]
    [InlineData("DELETE", "/api/blogposts/1")]
    public async Task WriteRequest_WithoutLogin_ReturnsUnauthorized(//nauthorized
        string method,
        string route)
    {
        // Arrange
        using var request = CreateWriteRequest(method, route);

        // Act
        var response = await CsrfTestHelper.SendAsync(_client, request);

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
        Assert.Null(response.Headers.Location);
    }

    // Aangemeld als Gast 403
    [Theory]
    [InlineData("POST", "/api/projects")]
    [InlineData("PUT", "/api/projects/1")]
    [InlineData("DELETE", "/api/projects/1")]
    [InlineData("POST", "/api/blogposts")]
    [InlineData("PUT", "/api/blogposts/1")]
    [InlineData("DELETE", "/api/blogposts/1")]
    public async Task WriteRequest_AsGuest_ReturnsForbidden(//als gast forbidden
        string method,
        string route)
    {
        // Arrange
        var email = $"test-{Guid.NewGuid():N}@example.com";

        try
        {
            await RegisterAndLoginAsync(email);

            using var request = CreateWriteRequest(method, route);

            // Act
            var response = await CsrfTestHelper.SendAsync(_client, request);

            // Assert
            Assert.Equal(
                HttpStatusCode.Forbidden,
                response.StatusCode);
            Assert.Null(response.Headers.Location);
        }
        finally
        {
            await DeleteTestUserAsync(email);
        }
    }

    // HTTP schrijfverzoek voorbereiden.
    private static HttpRequestMessage CreateWriteRequest(
        string method,
        string route)
    {
        var request = new HttpRequestMessage(
            new HttpMethod(method), route);

        if (method == "POST" || method == "PUT")
        {
            if (route.StartsWith("/api/projects"))
            {
                request.Content = JsonContent.Create(new
                {
                    Titel = "Autorisatie testproject",
                    Beschrijving = "Project voor autorisatietesten.",
                    Categorie = "ICT",
                    GitHubUrl = "https://github.com/example/test",
                    Datum = new DateOnly(2026, 11, 30),
                    Status = "In ontwikkeling",
                    Technologieen = new[] { "C#", "SQL" },
                    TechnischeDetails = new[] { "REST API" }
                });
            }
            else
            {
                request.Content = JsonContent.Create(new
                {
                    Titel = "Autorisatie testblogpost",
                    Inhoud = "Blogpost voor autorisatietesten.",
                    Publicatiedatum = new DateOnly(2026, 11, 30)
                });
            }
        }

        return request;
    }

    // Registreren en aanmelden als Gast.
    private async Task RegisterAndLoginAsync(string email)
    {
        var registerRequest = new RegisterRequest
        {
            Email = email,
            Password = TestPassword
        };

        var registerResponse = await CsrfTestHelper.SendAsync(
            _client,
            new HttpRequestMessage(HttpMethod.Post, "/api/auth/register")
            {
                Content = JsonContent.Create(registerRequest)
            });

        Assert.Equal(
            HttpStatusCode.Created,
            registerResponse.StatusCode);

        var loginRequest = new LoginRequest
        {
            Email = email,
            Password = TestPassword
        };

        var loginResponse = await CsrfTestHelper.SendAsync(
            _client,
            new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
            {
                Content = JsonContent.Create(loginRequest)
            });

        Assert.Equal(
            HttpStatusCode.OK,
            loginResponse.StatusCode);
    }

    // Testgebruiker verwijderen.
    private async Task DeleteTestUserAsync(string email)
    {
        using var scope = _factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        var user = await userManager.FindByEmailAsync(email);

        if (user is not null)
        {
            var result = await userManager.DeleteAsync(user);

            Assert.True(result.Succeeded);
        }
    }
}
