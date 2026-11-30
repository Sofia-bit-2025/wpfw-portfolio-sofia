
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

public sealed class ProjectsWriteApiTests
    : IClassFixture<PortfolioApiFactory>
{
    private readonly PortfolioApiFactory _factory;
    private readonly HttpClient _client;

    private readonly string _testPassword =
        $"Aa1!{Guid.NewGuid():N}";

    public ProjectsWriteApiTests(PortfolioApiFactory factory)
    {
        _factory = factory;

        using var scope = factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        // Testdatabase controleren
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

    // CRUD per rol
    [Theory]
    [InlineData("Editor")]
    [InlineData("Admin")]
    public async Task ProjectCrud_WithAuthorizedRole_Succeeds(
        string role)//Dezelfde CRUD test wordt uitgevoerd voor Editor en Admin
    {
        // Arrange
        var email = $"test-{Guid.NewGuid():N}@example.com";
        var title = $"Testproject-{Guid.NewGuid():N}";

        try
        {
            await RegisterAndLoginAsRoleAsync(email, role);

            var createRequest = new CreateProjectRequest
            {
                Titel = title,
                Beschrijving = "Project voor integratietesten.",
                Categorie = "ICT",
                GitHubUrl = "https://github.com/example/test",
                Datum = new DateOnly(2026, 11, 30),
                Status = "In ontwikkeling",
                Technologieen = ["C#", "SQL"],
                TechnischeDetails = ["REST API"]
            };

            // Act POST
            var createResponse = await _client.PostAsJsonAsync(
                "/api/projects", createRequest);

            // Assert 201
            Assert.Equal(//controle van de statuscode
                HttpStatusCode.Created,
                createResponse.StatusCode);

            var created = await createResponse.Content
                .ReadFromJsonAsync<ProjectResponse>();
            //controle van de database
            Assert.NotNull(created);
            Assert.True(created.Id > 0);
            Assert.Equal(title, created.Titel);

            // Database controleren
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<PortfolioDbContext>();

            var saved = await context.Set<Project>()
                .AsNoTracking()
                .SingleOrDefaultAsync(p => p.Id == created.Id);

            Assert.NotNull(saved);
            Assert.Equal(title, saved.Titel);

            // Arrange wijziging
            var updateRequest = new UpdateProjectRequest
            {
                Titel = title,
                Beschrijving = "Gewijzigd project.",
                Categorie = "ICT",
                GitHubUrl = "https://github.com/example/test",
                Datum = new DateOnly(2026, 11, 30),
                Status = "Afgerond",
                Technologieen = ["C#", "SQL"],
                TechnischeDetails = ["REST API"]
            };

            // Act PUT
            var updateResponse = await _client.PutAsJsonAsync(
                $"/api/projects/{created.Id}", updateRequest);

            // Assert204
            Assert.Equal(
                HttpStatusCode.NoContent,
                updateResponse.StatusCode);

            // Wijzigingen controleren
            var updated = await context.Set<Project>()
                .AsNoTracking()
                .SingleOrDefaultAsync(p => p.Id == created.Id);

            //Controle van de gewijzigde gegevens
            Assert.NotNull(updated);
            Assert.Equal("Afgerond", updated.Status);
            Assert.Equal(
                "Gewijzigd project.",
                updated.Beschrijving);

            // Act DELETE
            var deleteResponse = await _client.DeleteAsync(
                $"/api/projects/{created.Id}");

            // Assert 204
            Assert.Equal(//controle van de database en de statuscode.
                HttpStatusCode.NoContent,
                deleteResponse.StatusCode);

            // Verwijdering controleren
            Assert.False(await context.Set<Project>()
                .AnyAsync(p => p.Id == created.Id));

            // Act GET
            var getResponse = await _client.GetAsync(
                $"/api/projects/{created.Id}");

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



    //Validatie en negatieve tests
    // Ongeldige invoer testen
    [Fact]
    public async Task CreateProject_InvalidTitle_ReturnsBadRequest()
    {
        // Arrange
        var email = $"test-{Guid.NewGuid():N}@example.com";
        var description = $"Validatietest-{Guid.NewGuid():N}";

        try
        {
            await RegisterAndLoginAsRoleAsync(email, "Editor");

            var createRequest = new CreateProjectRequest
            {
                Titel = "A",
                Beschrijving = description,
                Categorie = "ICT",
                GitHubUrl = "https://github.com/example/test",
                Datum = new DateOnly(2026, 11, 30),
                Status = "In ontwikkeling",
                Technologieen = ["C#", "SQL"],
                TechnischeDetails = ["REST API"]
            };

            // Act POST
            var response = await _client.PostAsJsonAsync(
                "/api/projects", createRequest);

            // Assert 400
            Assert.Equal(
                HttpStatusCode.BadRequest,
                response.StatusCode);

            // Database controleren
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<PortfolioDbContext>();

            Assert.False(await context.Set<Project>()
                .AnyAsync(p => p.Beschrijving == description));
        }
        finally
        {
            // Cleanup
            await CleanupAsync(email, "A", description);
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

        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register", registerRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            registerResponse.StatusCode);

        using var scope = _factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        var user = await userManager.FindByEmailAsync(email);

        Assert.NotNull(user);

        // Gast rol verwijderen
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

        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login", loginRequest);

        Assert.Equal(
            HttpStatusCode.OK,
            loginResponse.StatusCode);
    }

    // Testgegevens opruimen
    private async Task CleanupAsync(
        string email,
        string title,
        string? description = null)
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        // Testdatabase controleren
        Assert.Equal(
            "PortfolioDatabase_Test",
            context.Database.GetDbConnection().Database);

        var projects = await context.Set<Project>()
            .Where(p => description == null
                ? p.Titel == title
                : p.Beschrijving == description)
            .ToListAsync();

        context.Set<Project>().RemoveRange(projects);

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
