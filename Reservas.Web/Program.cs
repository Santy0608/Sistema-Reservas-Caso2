using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Reservas.Abstracciones;
using Reservas.Datos;
using Reservas.Flujo;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Cuenta/Ingresar";
        o.AccessDeniedPath = "/Cuenta/Denegado";
        o.ExpireTimeSpan = TimeSpan.FromDays(30);
        o.SlidingExpiration = true;
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Lax;
        o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

builder.Services.AddAuthorization(o => o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

builder.Services.AddDatos();
builder.Services.AddFlujo();

var app = builder.Build();

// Usuarios de demostración
using (var alcance = app.Services.CreateScope())
{
    var cuentas = alcance.ServiceProvider.GetRequiredService<IServicioCuentas>();
    cuentas.Registrar("admin@reservas.local", "Administrador", app.Configuration["Semilla:ClaveAdmin"]!, RolUsuario.Admin);
    cuentas.Registrar("ana@reservas.local", "Ana Estudiante", app.Configuration["Semilla:ClaveEstudiante"]!, RolUsuario.Estudiante);
    cuentas.Registrar("luis@reservas.local", "Luis Estudiante", app.Configuration["Semilla:ClaveEstudiante"]!, RolUsuario.Estudiante);
}

// --- INICIO DEL PIPELINE DE MIDDLEWARES ---
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Salas}/{action=Index}/{id?}");
// --- FIN DEL PIPELINE DE MIDDLEWARES ---

app.Run();
