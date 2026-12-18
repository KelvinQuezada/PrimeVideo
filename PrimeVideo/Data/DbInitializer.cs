using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace PrimeVideo.Data;

/// <summary>
/// Crea los roles Administrador y Consulta y, de forma opcional, los usuarios
/// de prueba. Las credenciales se leen de user-secrets (BootstrapAdmin:*,
/// DemoSeller:*) o, como alternativa, de variables de entorno SEED_*.
/// </summary>
public static class DbInitializer
{
    public const string AdminRole = "Administrador";
    public const string ConsultaRole = "Consulta";

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in new[] { AdminRole, ConsultaRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await SeedUserAsync(
            userManager,
            configuration["BootstrapAdmin:Email"] ?? configuration["SEED_ADMIN_EMAIL"] ?? "admin@primevideo.local",
            configuration["BootstrapAdmin:Password"] ?? configuration["SEED_ADMIN_PASSWORD"],
            AdminRole);

        await SeedUserAsync(
            userManager,
            configuration["DemoSeller:Email"] ?? configuration["SEED_CONSULTA_EMAIL"] ?? "consulta@primevideo.local",
            configuration["DemoSeller:Password"] ?? configuration["SEED_CONSULTA_PASSWORD"],
            ConsultaRole);
    }

    private static async Task SeedUserAsync(
        UserManager<IdentityUser> userManager,
        string email,
        string? password,
        string role)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            // Sin contraseña configurada no se crea el usuario: evita credenciales en el código.
            return;
        }

        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"No se pudo crear el usuario {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}
