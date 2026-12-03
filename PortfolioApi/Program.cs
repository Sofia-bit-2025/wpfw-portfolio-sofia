using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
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

// Autorisatie configureren.
builder.Services.AddAuthorization();

builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IBlogpostService, BlogpostService>();

//verbindig met de frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalFrontend", policy =>
        policy.WithOrigins(
                "http://localhost:5500",
                "http://127.0.0.1:5500")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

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

if (app.Environment.IsDevelopment())
{
    app.UseCors("LocalFrontend");
}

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
