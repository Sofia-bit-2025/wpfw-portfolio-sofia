
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PortfolioApi.Data;
using PortfolioApi.DTOs;
using PortfolioApi.Models;

namespace PortfolioApi.Tests;

public sealed class BlogpostsWriteApiTests
    : IClassFixture<PortfolioApiFactory>
{
    private readonly PortfolioApiFactory _factory;
    private readonly HttpClient _client;

    private readonly string _testPassword =
        $"Aa1!{Guid.NewGuid():N}";

    public BlogpostsWriteApiTests(PortfolioApiFactory factory)
    {
        _factory = factory;

        using var scope = factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        // Testdatabase controleren.
        Assert.True(context.Database.IsInMemory());

        _client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true
            });
    }

    // CRUD per rol
    [Theory]
    [InlineData("Editor")]
    [InlineData("Admin")]
    public async Task BlogpostCrud_WithAuthorizedRole_Succeeds(
        string role)
    {
        // Arrange
        var email = $"test-{Guid.NewGuid():N}@example.com";
        var title = $"Testblogpost-{Guid.NewGuid():N}";

        try
        {
            await RegisterAndLoginAsRoleAsync(email, role);

            var createRequest = new CreateBlogpostRequest
            {
                Titel = title,
                Inhoud = "Blogpost voor integratietesten.",
                Publicatiedatum = new DateOnly(2026, 11, 30)
            };

            // Act POST
            var createResponse = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(HttpMethod.Post, "/api/blogposts")
                {
                    Content = JsonContent.Create(createRequest)
                });

            // Assert 201
            Assert.Equal(
                HttpStatusCode.Created,
                createResponse.StatusCode);

            var created = await createResponse.Content
                .ReadFromJsonAsync<BlogpostResponse>();

            Assert.NotNull(created);
            Assert.True(created.Id > 0);
            Assert.Equal(title, created.Titel);
            Assert.Equal(createRequest.Inhoud, created.Inhoud);
            Assert.Equal(
                createRequest.Publicatiedatum,
                created.Publicatiedatum);

            // Database controleren
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<PortfolioDbContext>();

            var saved = await context.Set<Blogpost>()
                .AsNoTracking()
                .SingleOrDefaultAsync(b => b.Id == created.Id);

            Assert.NotNull(saved);
            Assert.Equal(title, saved.Titel);
            Assert.Equal(createRequest.Inhoud, saved.Inhoud);
            Assert.Equal(
                createRequest.Publicatiedatum,
                saved.Publicatiedatum);

            // Arrange wijziging
            var updateRequest = new UpdateBlogpostRequest
            {
                Titel = title,
                Inhoud = "Gewijzigde inhoud van de blogpost.",
                Publicatiedatum = new DateOnly(2026, 12, 1)
            };

            // Act PUT
            var updateResponse = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(HttpMethod.Put, $"/api/blogposts/{created.Id}")
                {
                    Content = JsonContent.Create(updateRequest)
                });

            // Assert 204
            Assert.Equal(
                HttpStatusCode.NoContent,
                updateResponse.StatusCode);

            // Wijzigingen controleren
            var updated = await context.Set<Blogpost>()
                .AsNoTracking()
                .SingleOrDefaultAsync(b => b.Id == created.Id);

            Assert.NotNull(updated);
            Assert.Equal(title, updated.Titel);
            Assert.Equal(updateRequest.Inhoud, updated.Inhoud);
            Assert.Equal(
                updateRequest.Publicatiedatum,
                updated.Publicatiedatum);

            // Act DELETE
            var deleteResponse = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(
                    HttpMethod.Delete, $"/api/blogposts/{created.Id}"));

            // Assert 204
            Assert.Equal(
                HttpStatusCode.NoContent,
                deleteResponse.StatusCode);

            // Verwijdering controleren
            Assert.False(await context.Set<Blogpost>()
                .AnyAsync(b => b.Id == created.Id));

            // Act GET
            var getResponse = await _client.GetAsync(
                $"/api/blogposts/{created.Id}");

            // Assert 404
            Assert.Equal(
                HttpStatusCode.NotFound,
                getResponse.StatusCode);
        }
        finally
        {
            // Cleanup
            await CleanupAsync(email, title);
        }
    }

    // Ongeldige invoer testen
    [Fact]
    public async Task CreateBlogpost_InvalidTitle_ReturnsBadRequest()
    {
        // Arrange
        var email = $"test-{Guid.NewGuid():N}@example.com";
        var content = $"Validatietest-{Guid.NewGuid():N}";

        try
        {
            await RegisterAndLoginAsRoleAsync(email, "Editor");

            var createRequest = new CreateBlogpostRequest
            {
                Titel = "A",
                Inhoud = content,
                Publicatiedatum = new DateOnly(2026, 11, 30)
            };

            // Act POST
            var response = await CsrfTestHelper.SendAsync(
                _client,
                new HttpRequestMessage(HttpMethod.Post, "/api/blogposts")
                {
                    Content = JsonContent.Create(createRequest)
                });

            // Assert 400
            Assert.Equal(
                HttpStatusCode.BadRequest,
                response.StatusCode);

            // Database controleren
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<PortfolioDbContext>();

            Assert.False(await context.Set<Blogpost>()
                .AnyAsync(b => b.Inhoud == content));
        }
        finally
        {
            // Cleanup
            await CleanupAsync(email, "A", content);
        }
    }

    // Registratie en roltoekenning
    private async Task RegisterAndLoginAsRoleAsync(
        string email,
        string role)
    {
        var registerRequest = new RegisterRequest
        {
            Email = email,
            Password = _testPassword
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

        using var scope = _factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        var user = await userManager.FindByEmailAsync(email);

        Assert.NotNull(user);

        // Gast rol verwijderen.
        var removeResult = await userManager.RemoveFromRoleAsync(
            user, "Gast");

        Assert.True(removeResult.Succeeded);

        // Rol toekennen
        var addResult = await userManager.AddToRoleAsync(
            user, role);

        Assert.True(addResult.Succeeded);

        var roles = await userManager.GetRolesAsync(user);

        Assert.Equal(role, Assert.Single(roles));

        // Login
        var loginRequest = new LoginRequest
        {
            Email = email,
            Password = _testPassword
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

    // Testgegevens opruimen
    private async Task CleanupAsync(
        string email,
        string title,
        string? content = null)
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        // Testdatabase controleren.
        Assert.True(context.Database.IsInMemory());

        var blogposts = await context.Set<Blogpost>()
            .Where(b => content == null
                ? b.Titel == title
                : b.Inhoud == content)
            .ToListAsync();

        context.Set<Blogpost>().RemoveRange(blogposts);

        await context.SaveChangesAsync();

        // Testaccount verwijderen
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
