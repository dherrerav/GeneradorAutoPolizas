using GeneradorAutoPolizas.Web.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<SDK_Sesion>();
builder.Services.AddSingleton<MapeoCuentas>();
builder.Services.AddSingleton<SDK_Cuenta>();
builder.Services.AddScoped<SDK_Poliza>();
builder.Services.AddSingleton<LogPolizas>();
builder.Services.AddSingleton<LectorPolizaArchivo>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
