
using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PortfolioApi.Data;
using PortfolioApi.DTOs;
using PortfolioApi.Models;

namespace PortfolioApi.Tests;

public sealed class BlogpostsApiTests : IClassFixture<PortfolioApiFactory>
{
    private readonly HttpClient _client;
    private readonly PortfolioApiFactory _factory;

    public BlogpostsApiTests(PortfolioApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    // Test 1 publieke GET-route
    [Fact]
    public async Task GetBlogposts_WithoutLogin_ReturnsOk()
    {
        // Arrange
        const string route = "/api/blogposts";

        // Act
        var response = await _client.GetAsync(route);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // Test 2 bestaande blogpost ophalen
    [Fact]
    public async Task GetBlogpostById_ExistingId_ReturnsOk()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        // Veiligheidscontrole
        Assert.Equal(
            "PortfolioDatabase_Test",
            context.Database.GetDbConnection().Database);

        var blogpost = new Blogpost
        {
            Titel = "Testblogpost",
            Inhoud = "Blogpost voor integratietesten.",
            Publicatiedatum = new DateOnly(2026, 11, 30)
        };

        context.Set<Blogpost>().Add(blogpost);
        await context.SaveChangesAsync();

        try
        {
            // Act
            var response = await _client.GetAsync(
                $"/api/blogposts/{blogpost.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content
                .ReadFromJsonAsync<BlogpostResponse>();

            Assert.NotNull(result);
            Assert.Equal(blogpost.Id, result.Id);
            Assert.Equal(blogpost.Titel, result.Titel);
            Assert.Equal(blogpost.Inhoud, result.Inhoud);
            Assert.Equal(
                blogpost.Publicatiedatum,
                result.Publicatiedatum);
        }
        finally
        {
            // Cleanup
            context.Set<Blogpost>().Remove(blogpost);
            await context.SaveChangesAsync();
        }
    }

    // Test 3 onbekende blogpost ophalen
    [Fact]
    public async Task GetBlogpostById_UnknownId_ReturnsNotFound()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        const int unknownId = int.MaxValue;

        Assert.False(await context.Set<Blogpost>()
            .AnyAsync(b => b.Id == unknownId));

        // Act
        var response = await _client.GetAsync(
            $"/api/blogposts/{unknownId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
