
var builder = WebApplication.CreateBuilder(args);

// Registrar los servicios MVC.
builder.Services.AddControllersWithViews();

// Configurar la comunicación con Parqueo.Api.
var apiBaseUrl = builder.Configuration["ParqueoApi:BaseUrl"]
    ?? throw new InvalidOperationException(
        "No se configuró ParqueoApi:BaseUrl en appsettings.json.");

builder.Services.AddHttpClient("ParqueoApi", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();

// Configurar el manejo de errores.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Configurar la ruta predeterminada del MVC.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Automoviles}/{action=Index}/{id?}");


app.Run();
