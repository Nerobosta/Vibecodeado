using HelpDeskWeb.Commands;
namespace test_01K.Commands
{
    public static class CommandRunner
    {
        public static async Task<bool> TryRunAsync(string[] args, IServiceProvider services)
        {
            if (args.Length == 0) return false;

            var availableCommands = new List<ICommand>
        {
            new SeedRolesCommand(),
            new SeedAdminCommand(),
            new SeedUserCommand()
            // agregás nuevos comandos acá a futuro
        };

            var requestedName = args[0];
            var selectedCommand = availableCommands.FirstOrDefault(candidate => candidate.Name == requestedName);

            if (selectedCommand == null)
            {
                Console.WriteLine($"Comando no reconocido: {requestedName}");
                Console.WriteLine("Comandos disponibles: " + string.Join(", ", availableCommands.Select(candidate => candidate.Name)));
                return true; // se consumió el arg aunque no se reconoció el comando
            }

            await selectedCommand.ExecuteAsync(services, args.Skip(1).ToArray());
            return true;
        }
    }
}
