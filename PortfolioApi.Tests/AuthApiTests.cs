
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PortfolioApi.Data;
using PortfolioApi.DTOs;

namespace PortfolioApi.Tests;

public sealed class AuthApiTests : IClassFixture<PortfolioApiFactory>
{
    private readonly HttpClient _client;
    private readonly PortfolioApiFactory _factory;

    private const string TestPassword = "TestPassword123!";

    public AuthApiTests(PortfolioApiFactory factory)
    {
        _factory = factory;

        using var scope = factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        // Veiligheidscontrole
        Assert.Equal(
            "PortfolioDatabase_Test",
            context.Database.GetDbConnection().Database);

        _client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true
            });
    }

    // Test 1 registratie en Gast rol
    [Fact]
    public async Task Register_ValidRequest_ReturnsCreatedAndGuestRole()//automatisch gast rol
    {
        // Arrange
        var email = $"test-{Guid.NewGuid():N}@example.com";

        var request = new RegisterRequest
        {
            Email = email,
            Password = TestPassword
        };

        try
        {
            // Act
            var response = await _client.PostAsJsonAsync(
                "/api/auth/register", request);

            // Assert
            Assert.Equal(
                HttpStatusCode.Created,
                response.StatusCode);

            using var scope = _factory.Services.CreateScope();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>();

            var user = await userManager.FindByEmailAsync(email);

            Assert.NotNull(user);

            var roles = await userManager.GetRolesAsync(user);

            Assert.Equal("Gast", Assert.Single(roles));
        }
        finally
        {
            await DeleteTestUserAsync(email);
        }
    }

    // Test 2 ongeldige registratie
    [Fact]
    public async Task Register_InvalidEmail_ReturnsBadRequest()//Ongeldige registratie
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "ongeldig-emailadres",
            Password = TestPassword
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/auth/register", request);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    // Test 3 geslaagde login en cookie
    [Fact]
    public async Task Login_ValidCredentials_ReturnsOkAndCookie()
    {
        // Arrange
        var email = $"test-{Guid.NewGuid():N}@example.com";

        try
        {
            await RegisterTestUserAsync(email);

            var request = new LoginRequest
            {
                Email = email,
                Password = TestPassword
            };

            // Act
            var response = await _client.PostAsJsonAsync(
                "/api/auth/login", request);

            // Assert
            Assert.Equal(
                HttpStatusCode.OK,
                response.StatusCode);

            Assert.True(
                response.Headers.TryGetValues(
                    "Set-Cookie", out var cookies));

            Assert.Contains(cookies!,
                cookie => cookie.StartsWith(
                    ".AspNetCore.Identity.Application="));
        }
        finally
        {
            await DeleteTestUserAsync(email);
        }
    }

    // Test 4 verkeerd wachtwoord
    [Fact]
    public async Task Login_InvalidPassword_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"test-{Guid.NewGuid():N}@example.com";

        try
        {
            await RegisterTestUserAsync(email);

            var request = new LoginRequest
            {
                Email = email,
                Password = "WrongPassword123!"
            };

            // Act
            var response = await _client.PostAsJsonAsync(
                "/api/auth/login", request);

            // Assert
            Assert.Equal(
                HttpStatusCode.Unauthorized,
                response.StatusCode);
        }
        finally
        {
            await DeleteTestUserAsync(email);
        }
    }

    // Test 5 onbekende gebruiker
    [Fact]
    public async Task Login_UnknownUser_ReturnsUnauthorized()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = $"unknown-{Guid.NewGuid():N}@example.com",
            Password = TestPassword
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/auth/login", request);

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    //  testgebruiker registreren
    private async Task RegisterTestUserAsync(string email)
    {
        var request = new RegisterRequest
        {
            Email = email,
            Password = TestPassword
        };

        var response = await _client.PostAsJsonAsync(
            "/api/auth/register", request);

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);
    }

    // testgebruiker opruimen
    private async Task DeleteTestUserAsync(string email)
    {
        using var scope = _factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        var user = await userManager.FindByEmailAsync(email);

        if (user is not null)
        {
            var result = await userManager.DeleteAsync(user);

            Assert.True(
                result.Succeeded,
                "Testgebruiker kon niet worden verwijderd.");
        }
    }
}
