using AutoMapper;
using PracticaProgramada01BLL.Mapeos;
using PracticaProgramada01BLL.Servicios;
using PracticaProgramada01DAL.Repositorios;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// AutoMapper
//builder.Services.AddAutoMapper(typeof(MapeoClases));
builder.Services.AddAutoMapper(cfg => { }, typeof(MapeoClases));

// DI
builder.Services.AddSingleton<IClientesRepositorio, ClientesRepositorio>(); // memoria
builder.Services.AddScoped<IClientesServicio, ClienteServicio>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cliente}/{action=Index}/{id?}");

app.Run();
