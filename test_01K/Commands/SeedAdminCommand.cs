using Microsoft.AspNetCore.Identity;
using test_01K.Models;
using test_01K.Commands;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace HelpDeskWeb.Commands
{
    public class SeedAdminCommand : ICommand
    {
        public string Name => "seed:admin";

        public async Task ExecuteAsync(IServiceProvider services, string[] args)
        {
            var userManager = services.GetRequiredService<UserManager<User>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var configuration = services.GetRequiredService<IConfiguration>();

            // Configurar con User Secrets o un gestor de secretos; no guardar contraseñas en appsettings.
            var email = configuration["Admin:Email"];
            var password = configuration["Admin:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Faltan Admin:Email y/o Admin:Password. Configúralos mediante User Secrets o un gestor de secretos.");
                return;
            }

            foreach (var roleName in new[] { "Administrador", "Admin" })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                    if (!roleResult.Succeeded)
                    {
                        Console.WriteLine($"No se pudo crear el rol {roleName}: {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
                        return;
                    }
                }
            }

            var user = await userManager.FindByEmailAsync(email);
            var created = user == null;

            if (user == null)
            {
                user = new User
                {
                    UserName = email,
                    Email = email,
                    FullName = "Administrador",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"Error: {error.Description}");
                    }
                    return;
                }
            }
            else
            {
                // El secreto configurado define explícitamente la credencial de este administrador.
                var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
                var resetResult = await userManager.ResetPasswordAsync(user, resetToken, password);
                if (!resetResult.Succeeded)
                {
                    foreach (var error in resetResult.Errors)
                    {
                        Console.WriteLine($"No se pudo actualizar la contraseña: {error.Description}");
                    }
                    return;
                }
            }

            foreach (var roleName in new[] { "Administrador", "Admin" })
            {
                if (!await userManager.IsInRoleAsync(user, roleName))
                {
                    var roleResult = await userManager.AddToRoleAsync(user, roleName);
                    if (!roleResult.Succeeded)
                    {
                        Console.WriteLine($"No se pudo asignar el rol {roleName}: {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
                        return;
                    }
                }
            }

            Console.WriteLine(created ? "Usuario administrador creado y roles asignados." : "Roles de administrador asignados al usuario existente.");
        }
    }
}
