using ClinicaDental.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔧 Servicios
builder.Services.AddControllersWithViews();

// Sesión
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// DB MySQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 36))
    )
);

var app = builder.Build();

// 🔧 Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

// 🔧 Rutas

// API con attribute routing (ApiController, etc.)
app.MapControllers();

// MVC convencional (vistas)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Atajos para los logins (según tus controladores y vistas actuales)
app.MapControllerRoute(
    name: "loginAdmin",
    pattern: "login",
    defaults: new { controller = "Login", action = "Index" }
);

app.MapControllerRoute(
    name: "loginPaciente",
    pattern: "loginpaciente",
    defaults: new { controller = "PacienteLogin", action = "Index" }
);

app.Run();
