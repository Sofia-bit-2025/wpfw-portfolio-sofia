using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PortfolioApi.Data;
using PortfolioApi.DTOs;

namespace PortfolioApi.Tests;

public sealed class RegistrationFailureTests
{
    // Mislukte registratie en accountverwijdering testen.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Register_RoleAssignmentFails_ReturnsServerError(
        bool deleteFails)
    {
        // Arrange
        using var factory = new PortfolioApiFactory();

        using var testFactory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<UserManager<IdentityUser>>();

                services.AddScoped<UserManager<IdentityUser>>(provider =>
                    new FailingUserManager(
                        provider,
                        deleteFails));
            });
        });

        using var scope = testFactory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        // Veiligheidscontrole.
        Assert.True(context.Database.IsInMemory());

        using var client = testFactory.CreateClient();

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

        // Act
        using var response =
            await CsrfTestHelper.SendAsync(client, request);

        // Assert
        Assert.Equal(
            HttpStatusCode.InternalServerError,
            response.StatusCode);

        var user = await context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Email == email);

        if (deleteFails)
        {
            Assert.NotNull(user);
        }
        else
        {
            Assert.Null(user);
        }
    }

    // Identity fouten  tijdens tests simuleren.
    private sealed class FailingUserManager
        : UserManager<IdentityUser>
    {
        private readonly bool _deleteFails;

        public FailingUserManager(
            IServiceProvider provider,
            bool deleteFails)
            : base(
                provider.GetRequiredService<IUserStore<IdentityUser>>(),
                provider.GetRequiredService<IOptions<IdentityOptions>>(),
                provider.GetRequiredService<IPasswordHasher<IdentityUser>>(),
                provider.GetServices<IUserValidator<IdentityUser>>(),
                provider.GetServices<IPasswordValidator<IdentityUser>>(),
                provider.GetRequiredService<ILookupNormalizer>(),
                provider.GetRequiredService<IdentityErrorDescriber>(),
                provider,
                provider.GetRequiredService<ILogger<UserManager<IdentityUser>>>())
        {
            _deleteFails = deleteFails;
        }

        public override Task<IdentityResult> AddToRoleAsync(
            IdentityUser user,
            string role)
        {
            return Task.FromResult(IdentityResult.Failed(
                new IdentityError
                {
                    Code = "TestRoleFailure",
                    Description = "Gesimuleerde roltoekenningsfout."
                }));
        }

        public override Task<IdentityResult> DeleteAsync(
            IdentityUser user)
        {
            if (_deleteFails)
            {
                return Task.FromResult(IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "TestDeleteFailure",
                        Description = "Gesimuleerde verwijderfout."
                    }));
            }

            return base.DeleteAsync(user);
        }
    }
}
