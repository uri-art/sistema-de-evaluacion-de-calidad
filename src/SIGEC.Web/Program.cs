using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;
using SIGEC.Application;
using SIGEC.Application.Seguridad;
using SIGEC.Infrastructure;
using SIGEC.Infrastructure.Seguridad;
using SIGEC.Web.Seguridad;

var crearAdmin = args.Contains("--crear-admin", StringComparer.Ordinal);
var builder = WebApplication.CreateBuilder(args.Where(x => x != "--crear-admin").ToArray());
var connection = builder.Configuration.GetConnectionString("SigecDb");
if (string.IsNullOrWhiteSpace(connection))
    throw new InvalidOperationException("Configura ConnectionStrings:SigecDb mediante User Secrets.");

builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddDbContext<SigecDbContext>(o => o.UseSqlServer(connection));
builder.Services.AddScoped<IConexionDiagnostico, ConexionDiagnostico>();
builder.Services.AddDbContext<SeguridadDbContext>(o => o.UseSqlServer(connection));
builder.Services.AddScoped<BitacoraServicio>();

builder.Services.AddIdentity<UsuarioSigec, IdentityRole>(o =>
{
    o.User.RequireUniqueEmail = true;
    o.Password.RequiredLength = 12;
    o.Password.RequireDigit = true;
    o.Password.RequireUppercase = true;
    o.Password.RequireLowercase = true;
    o.Password.RequireNonAlphanumeric = true;
    o.Password.RequiredUniqueChars = 5;
    o.Lockout.AllowedForNewUsers = true;
    o.Lockout.MaxFailedAccessAttempts = 5;
    o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    o.Stores.MaxLengthForKeys = 128;
}).AddEntityFrameworkStores<SeguridadDbContext>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o =>
{
    o.Cookie.Name = "__Host-SIGEC";
    o.Cookie.HttpOnly = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.Cookie.Path = "/";
    o.LoginPath = "/Account/Login";
    o.AccessDeniedPath = "/Account/Denegado";
    o.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    o.SlidingExpiration = true;
});
builder.Services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.Zero);
builder.Services.AddAuthorization(o =>
{
    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().RequireRole(Roles.Todos).Build();
    o.DefaultPolicy = policy;
    o.FallbackPolicy = policy;
    o.AddPolicy("Administracion", p => p.RequireAuthenticatedUser().RequireRole(Roles.Administrador));
    o.AddPolicy("Evaluar", p => p.RequireAuthenticatedUser().RequireRole(Roles.Administrador, Roles.Auditor));
    o.AddPolicy("Capturar", p => p.RequireAuthenticatedUser().RequireRole(Roles.Administrador, Roles.Responsable));
});
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 15, Window = TimeSpan.FromMinutes(1), QueueLimit = 0, AutoReplenishment = true }));
});

var app = builder.Build();
if (crearAdmin)
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException("El alta inicial solo está habilitada en Development.");
    await AltaInicial.EjecutarAsync(app.Services);
    return;
}
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.Use(async (context, next) =>
{
    context.Response.Headers["Cache-Control"] = "no-store";
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    await next();
});
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
