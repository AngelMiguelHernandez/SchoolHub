
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuración cadena de conexión
builder.Services.AddDbContext<ProyectoWeb.Datos.Contexto>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Agregar servicios de Razor Pages
builder.Services.AddRazorPages();

// 🔹 Configurar autenticación con cookies (antes de Build)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Login"; // ajusta según la ubicación de tu .cshtml
        options.LogoutPath = "/Login/LogOut";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// 🔹 Importante: primero Authentication, luego Authorization
app.UseAuthentication();
app.UseAuthorization();

// Redirigir "/" a tu página pública
app.MapGet("/", context =>
{
    context.Response.Redirect("/Publico/frist");
    return Task.CompletedTask;
});

app.MapRazorPages();
app.Run();
