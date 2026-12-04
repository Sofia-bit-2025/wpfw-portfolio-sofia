using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication.Cookies;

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

        // Veiligheidscontrole.
        Assert.True(context.Database.IsInMemory());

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
            var response = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(HttpMethod.Post, "/api/auth/register")
                {
                    Content = JsonContent.Create(request)
                });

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
        var response = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(HttpMethod.Post, "/api/auth/register")
                {
                    Content = JsonContent.Create(request)
                });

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
            var response = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
                {
                    Content = JsonContent.Create(request)
                });

            // Assert
            Assert.Equal(
                HttpStatusCode.OK,
                response.StatusCode);

            Assert.True(
                response.Headers.TryGetValues(
                    "Set-Cookie", out var cookies));

            var authCookie = Assert.Single(
                cookies!,
                cookie => cookie.StartsWith(
                    ".AspNetCore.Identity.Application="));

            // Cookiebeveiliging controleren.
            Assert.Contains("; httponly", authCookie,
                StringComparison.OrdinalIgnoreCase);

            Assert.Contains("; samesite=lax", authCookie,
                StringComparison.OrdinalIgnoreCase);

            Assert.DoesNotContain("; secure", authCookie,
                StringComparison.OrdinalIgnoreCase);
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
            var response = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
                {
                    Content = JsonContent.Create(request)
                });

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
        var response = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
                {
                    Content = JsonContent.Create(request)
                });

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    // Test 6 gebruiker afmelden
    [Fact]
    public async Task Logout_AuthenticatedUser_ReturnsNoContent()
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

            var loginResponse = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
                {
                    Content = JsonContent.Create(request)
                });

            Assert.Equal(
                HttpStatusCode.OK,
                loginResponse.StatusCode);

            // Toegang voor Gast controleren.
            var beforeLogout = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(
                    HttpMethod.Delete, "/api/projects/1"));

            Assert.Equal(
                HttpStatusCode.Forbidden,
                beforeLogout.StatusCode);

            // Act
            var response = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(
                    HttpMethod.Post, "/api/auth/logout"));

            // Assert
            Assert.Equal(
                HttpStatusCode.NoContent,
                response.StatusCode);

            var afterLogout = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(
                    HttpMethod.Delete, "/api/projects/1"));

            Assert.Equal(
                HttpStatusCode.Unauthorized,
                afterLogout.StatusCode);
        }
        finally
        {
            await DeleteTestUserAsync(email);
        }
    }

    // Test 7 actuele gebruiker en rollen ophalen
    [Fact]
    public async Task Me_AuthenticatedUser_ReturnsEmailAndRoles()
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

            var loginResponse = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
                {
                    Content = JsonContent.Create(request)
                });

            Assert.Equal(
                HttpStatusCode.OK,
                loginResponse.StatusCode);

            // Act
            var response = await _client.GetAsync(
                "/api/auth/me");

            // Assert
            Assert.Equal(
                HttpStatusCode.OK,
                response.StatusCode);

            var user = await response.Content
                .ReadFromJsonAsync<AuthResponse>();

            Assert.NotNull(user);
            Assert.Equal(email, user.Email);
            Assert.Equal("Gast", Assert.Single(user.Roles));
        }
        finally
        {
            await DeleteTestUserAsync(email);
        }
    }

    // Test 8 gebruikerssessie zonder login
    [Fact]
    public async Task Me_WithoutLogin_ReturnsUnauthorized()
    {
        // Arrange
        // Geen gebruiker aangemeld.

        // Act
        var response = await _client.GetAsync(
            "/api/auth/me");

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    // HTTPS cookie controleren.
    [Fact]
    public async Task Login_HttpsRequest_ReturnsSecureCookie()
    {
        // Arrange
        var email = $"test-{Guid.NewGuid():N}@example.com";

        using var httpsClient = _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false,
                HandleCookies = true
            });

        try
        {
            await RegisterTestUserAsync(email);

            var request = new LoginRequest
            {
                Email = email,
                Password = TestPassword
            };

            // Act
            var response = await CsrfTestHelper.SendAsync(
                httpsClient,
                new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
                {
                    Content = JsonContent.Create(request)
                });

            // Assert
            Assert.Equal(
                HttpStatusCode.OK,
                response.StatusCode);

            Assert.True(
                response.Headers.TryGetValues(
                    "Set-Cookie", out var cookies));

            var authCookie = Assert.Single(
                cookies!,
                cookie => cookie.StartsWith(
                    ".AspNetCore.Identity.Application="));

            Assert.Contains("; secure", authCookie,
                StringComparison.OrdinalIgnoreCase);

            Assert.Contains("; httponly", authCookie,
                StringComparison.OrdinalIgnoreCase);

            Assert.Contains("; samesite=lax", authCookie,
                StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            await DeleteTestUserAsync(email);
        }
    }

    // Cookieconfiguratie in productie controleren.
    [Fact]
    public void CookieConfiguration_Production_RequiresSecureCookie()
    {
        // Arrange
        using var factory = new PortfolioApiFactory("Production");
        using var scope = factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        // Veiligheidscontrole.
        Assert.True(context.Database.IsInMemory());

        // Act
        var options = scope.ServiceProvider
            .GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(IdentityConstants.ApplicationScheme);

        // Assert
        Assert.True(options.Cookie.HttpOnly);

        Assert.Equal(
            SameSiteMode.Lax,
            options.Cookie.SameSite);

        Assert.Equal(
            CookieSecurePolicy.Always,
            options.Cookie.SecurePolicy);
    }

    // Testgebruiker registreren.
    private async Task RegisterTestUserAsync(string email)
    {
        var request = new RegisterRequest
        {
            Email = email,
            Password = TestPassword
        };

        var response = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(HttpMethod.Post, "/api/auth/register")
                {
                    Content = JsonContent.Create(request)
                });

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);
    }

    // Testgebruiker opruimen.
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
