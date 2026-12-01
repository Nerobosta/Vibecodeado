using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using test_01K.Commands;
using test_01K.Data;
using test_01K.Models;

var startupArgs = args;
var hostBuilder = WebApplication.CreateBuilder(startupArgs);

// 1. Obtener la cadena de conexión del appsettings.json
var connectionString = hostBuilder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// 2. Registrar DbContext con SQL Server
hostBuilder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(connectionString)
);

// 3. Configurar ASP.NET Core Identity
hostBuilder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 12;

    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddEntityFrameworkStores<AppDBContext>()
.AddDefaultTokenProviders();

// 4. MVC usa la cookie de Identity; los endpoints API seleccionan JWT explícitamente.
hostBuilder.Services.AddAuthentication(options =>
{
    // Las vistas MVC usan la cookie de Identity; JWT se selecciona explícitamente en la API.
    options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, jwtOptions =>
{
    var jwtConfig = hostBuilder.Configuration.GetSection("Jwt");
    var signingSecret = jwtConfig["Key"] ?? throw new InvalidOperationException("Falta Jwt:Key; configúralo en User Secrets o en un gestor de secretos.");
    if (Encoding.UTF8.GetByteCount(signingSecret) < 32)
    {
        throw new InvalidOperationException("Jwt:Key debe contener al menos 32 bytes; configúralo en User Secrets o en un gestor de secretos.");
    }

    jwtOptions.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidIssuer = jwtConfig["Issuer"],
        ValidAudience = jwtConfig["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingSecret)),
        NameClaimType = ClaimTypes.NameIdentifier,
        RoleClaimType = ClaimTypes.Role
    };
});

// 5. Agregar controladores, vistas y soporte para API
hostBuilder.Services.AddControllersWithViews();

var webApp = hostBuilder.Build();

// Interceptar comandos ANTES de levantar el servidor web (seed:roles, seed:admin, etc.)
using (var serviceScope = webApp.Services.CreateScope())
{
    bool commandWasHandled = await CommandRunner.TryRunAsync(startupArgs, serviceScope.ServiceProvider);

    if (commandWasHandled)
    {
        return; // Termina el programa sin levantar el sitio web
    }
}

// Configurar el pipeline de peticiones HTTP
if (!webApp.Environment.IsDevelopment())
{
    webApp.UseExceptionHandler("/Home/Error");
    webApp.UseHsts();
}

webApp.UseHttpsRedirection();
webApp.UseRouting();

webApp.UseAuthentication();
webApp.UseAuthorization();

webApp.MapStaticAssets();

// Importante para habilitar rutas de API (ej. [Route("api/[controller]")])
webApp.MapControllers();

webApp.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

webApp.Run();
