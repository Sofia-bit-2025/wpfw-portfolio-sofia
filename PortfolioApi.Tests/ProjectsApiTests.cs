
using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PortfolioApi.Data;
using PortfolioApi.DTOs;
using PortfolioApi.Models;

namespace PortfolioApi.Tests;

public sealed class ProjectsApiTests : IClassFixture<PortfolioApiFactory>
{
    private readonly HttpClient _client;
    private readonly PortfolioApiFactory _factory;

    public ProjectsApiTests(PortfolioApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    // Test 1 publieke GET route
    [Fact]
    public async Task GetProjects_WithoutLogin_ReturnsOk()
    {
        // Arrange
        const string route = "/api/projects";

        // Act
        var response = await _client.GetAsync(route);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // Test 2 database isolatie
    [Fact]
    public void DatabaseConnection_UsesTestDatabase()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        // Act
        var actualDatabase = context.Database
            .GetDbConnection().Database;

        // Assert
        Assert.Equal("PortfolioDatabase_Test", actualDatabase);
    }

    // Test 3 bestaand project ophalen
    [Fact]
    public async Task GetProjectById_ExistingId_ReturnsOk()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        // Veiligheidscontrole
        Assert.Equal(
            "PortfolioDatabase_Test",
            context.Database.GetDbConnection().Database);

        var project = new Project
        {
            Titel = "Testproject",
            Beschrijving = "Project voor integratietesten.",
            Categorie = "ICT",
            GitHubUrl = "https://github.com/example/test",
            Datum = new DateOnly(2026, 11, 30),
            Status = "In ontwikkeling",
            Technologieen = ["C#", "SQL"],
            TechnischeDetails = ["REST API"]
        };

        context.Set<Project>().Add(project);
        await context.SaveChangesAsync();

        try
        {
            // Act
            var response = await _client.GetAsync(
                $"/api/projects/{project.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content
                .ReadFromJsonAsync<ProjectResponse>();

            Assert.NotNull(result);
            Assert.Equal(project.Id, result.Id);
            Assert.Equal(project.Titel, result.Titel);
        }
        finally
        {
            // Cleanup
            context.Set<Project>().Remove(project);
            await context.SaveChangesAsync();
        }
    }

    // Test 4 onbekend project ophalen
    [Fact]
    public async Task GetProjectById_UnknownId_ReturnsNotFound()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        const int unknownId = int.MaxValue;

        Assert.False(await context.Set<Project>()
            .AnyAsync(p => p.Id == unknownId));

        // Act
        var response = await _client.GetAsync(
            $"/api/projects/{unknownId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
