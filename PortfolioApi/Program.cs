using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers met centrale CSRF-validatie configureren.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(
        new AutoValidateAntiforgeryTokenAttribute());
});
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();

// DbContext configureren voor SQL Server.
builder.Services.AddDbContext<PortfolioDbContext>(
    (serviceProvider, options) =>
    {
        var configuration = serviceProvider
            .GetRequiredService<IConfiguration>();

        var connectionString = configuration
            .GetConnectionString("PortfolioDatabase");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Configureer ConnectionStrings:PortfolioDatabase via user secrets of een andere configuratiebron.");
        }

        options.UseSqlServer(connectionString);
    });

// Identity configureren.
builder.Services
    .AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<PortfolioDbContext>()
    .AddDefaultTokenProviders();

// Authenticatiecookie configureren per omgeving.
var securePolicy = builder.Environment.IsDevelopment()
    || builder.Environment.IsEnvironment("Testing")
    ? CookieSecurePolicy.SameAsRequest
    : CookieSecurePolicy.Always;

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = securePolicy;
});

// Antiforgery configureren.
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = securePolicy;
});

// Autorisatie configureren.
builder.Services.AddAuthorization();

builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IBlogpostService, BlogpostService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler();
}

app.UseRouting();

// toegang controleren
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

//seeder aanroep.
await IdentitySeeder.SeedRolesAsync(app.Services);

app.Run();
public partial class Program
{
}
