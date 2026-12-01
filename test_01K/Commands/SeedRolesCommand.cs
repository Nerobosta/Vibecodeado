using Microsoft.AspNetCore.Identity;

namespace test_01K.Commands
{
    public class SeedRolesCommand: ICommand
    {
        public string Name => "seed:roles";

        public async Task ExecuteAsync(IServiceProvider services, string[] args)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            // Conserva los nombres antiguos para no invalidar cuentas ya existentes.
            string[] roles = { "Administrador", "Admin", "Usuario", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole(role));
                    if (!result.Succeeded)
                    {
                        Console.WriteLine($"No se pudo crear el rol {role}: {string.Join(", ", result.Errors.Select(error => error.Description))}");
                        return;
                    }
                    Console.WriteLine($"Rol creado: {role}");
                }
                else
                {
                    Console.WriteLine($"Rol ya existe: {role}");
                }
            }

            Console.WriteLine("Seed de roles completado.");
        }
    }
}
