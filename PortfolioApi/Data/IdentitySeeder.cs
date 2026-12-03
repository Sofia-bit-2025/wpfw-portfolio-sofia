using Microsoft.AspNetCore.Identity;

namespace PortfolioApi.Data;

public static class IdentitySeeder
{
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        // Benodigde rollen definiëren.
        string[] roles = ["Gast", "Editor", "Admin"];

        // Controleren of rollen al bestaan.
        foreach (var role in roles)
        {
            if (await roleManager.RoleExistsAsync(role))
            {
                continue;
            }

            // Ontbrekende rol aanmaken.
            var result = await roleManager.CreateAsync(new IdentityRole(role));

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Rol '{role}' kon niet worden aangemaakt: {errors}");
            }
        }
    }
}