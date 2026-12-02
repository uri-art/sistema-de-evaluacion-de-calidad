using Microsoft.EntityFrameworkCore;
using SIGEC.Application;
using SIGEC.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var connection = builder.Configuration.GetConnectionString("SigecDb");
if (!string.IsNullOrWhiteSpace(connection))
{
    builder.Services.AddDbContext<SigecDbContext>(options => options.UseSqlServer(connection));
    builder.Services.AddScoped<IConexionDiagnostico, ConexionDiagnostico>();
}
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
