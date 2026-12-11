using CrudMantenimientos.Repositories;
using CrudMantenimientos.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Inyección de dependencias (Capa de Datos y Capa de Negocio)
builder.Services.AddScoped<CatalogoRepository>();
builder.Services.AddScoped<MantenimientoRepository>();
builder.Services.AddScoped<CatalogoService>();
builder.Services.AddScoped<MantenimientoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Mantenimientos}/{action=Index}/{id?}");

app.Run();