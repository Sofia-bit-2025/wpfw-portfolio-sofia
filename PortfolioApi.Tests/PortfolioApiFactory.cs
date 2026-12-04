using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using PortfolioApi.Data;

namespace PortfolioApi.Tests;

public sealed class PortfolioApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName =
        $"PortfolioTest_{Guid.NewGuid():N}";

    private readonly string _environment;

    public PortfolioApiFactory() : this("Testing")
    {
    }

    internal PortfolioApiFactory(string environment)
    {
        _environment = environment;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(_environment);

        // EF Core logmeldingen beperken tot waarschuwingen en fouten.
        builder.ConfigureLogging(logging =>
        {
            logging.AddFilter(
                "Microsoft.EntityFrameworkCore",
                LogLevel.Warning);
        });

        builder.ConfigureTestServices(services =>
        {
            // Bestaande databaseconfiguratie verwijderen.
            services.RemoveAll<PortfolioDbContext>();
            services.RemoveAll<DbContextOptions<PortfolioDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<PortfolioDbContext>>();

            // Tijdelijke testdatabase registreren.
            services.AddDbContext<PortfolioDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));
        });
    }
}
