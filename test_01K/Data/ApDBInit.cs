using Microsoft.AspNetCore.Identity;

namespace test_01K.Data
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            // Conserva roles anteriores; la cuenta admin se aprovisiona con seed:admin
            // y secretos externos, nunca con una contraseña fija en el código.
            string[] roleNames = { "Administrador", "Admin", "Usuario", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException($"No se pudo crear el rol {roleName}: {string.Join(", ", result.Errors.Select(error => error.Description))}");
                    }
                }
            }
        }
    }
}