using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using PrimeVideo.Data;
using PrimeVideo.Services;

var builder = WebApplication.CreateBuilder(args);

// Cadena única: user-secrets (ConnectionStrings:PrimeVideoConnection) o variable de entorno
// ConnectionStrings__PrimeVideoConnection. Nunca se almacena en el repositorio.
var connectionString = builder.Configuration.GetConnectionString("PrimeVideoConnection")
    ?? throw new InvalidOperationException(
        "Falta ConnectionStrings:PrimeVideoConnection. Configúrela con dotnet user-secrets set o como variable de entorno ConnectionStrings__PrimeVideoConnection.");

// Contexto Database First (catálogo comercial) y contexto Code First (Identity + Favoritos).
builder.Services.AddDbContext<PrimeVideoContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // Confirmación SMTP opcional (ver README).
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Registro explícito del store con roles (garantiza IUserRoleStore en .NET 10).
builder.Services.AddScoped<IUserStore<IdentityUser>,
    UserStore<IdentityUser, IdentityRole, ApplicationDbContext, string>>();
builder.Services.AddScoped<IRoleStore<IdentityRole>,
    RoleStore<IdentityRole, ApplicationDbContext, string>>();

builder.Services.AddScoped<IEmailSender<IdentityUser>, SmtpEmailSender>();
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(DbInitializer.AdminRole));
});

// Login federado opcional: solo se habilita si hay credenciales externas.
var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
{
    builder.Services.AddAuthentication()
        .AddGoogle(options =>
        {
            options.ClientId = googleClientId;
            options.ClientSecret = googleClientSecret;
            options.CallbackPath = "/signin-google";
        });
}

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // Páginas de Identity en Areas/Identity/Pages.

var app = builder.Build();

// Aplica las migraciones Code First de Identity/Favoritos y siembra roles.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    services.GetRequiredService<ApplicationDbContext>().Database.Migrate();
    await DbInitializer.SeedAsync(services, app.Configuration);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
