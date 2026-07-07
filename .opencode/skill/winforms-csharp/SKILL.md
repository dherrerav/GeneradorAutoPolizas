---
name: aspnet-web
description: Use cuando trabajes con ASP.NET Core 8 Web API + archivos estáticos. Cubre Controllers, Program.cs, static files, upload de XML, CORS para LAN, y patrones REST.
---

# ASP.NET Core 8 Web — Patrones del proyecto

## Program.cs (Minimal API / Middleware)

```csharp
var builder = WebApplication.CreateBuilder(args);

// Servicios
builder.Services.AddControllers();
builder.Services.AddSingleton<SDK_Sesion>(); // COM session (Windows-only)

var app = builder.Build();

// Static files (wwwroot para HTML/JS/CSS)
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
```

## Controladores REST

```csharp
[ApiController]
[Route("api/[controller]")]
public class SesionController : ControllerBase
{
    private readonly SDK_Sesion _sesion;

    public SesionController(SDK_Sesion sesion)
    {
        _sesion = sesion;
    }

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new { conectado = _sesion.conexionActiva });
    }

    [HttpPost("conectar")]
    public IActionResult Conectar()
    {
        try
        {
            _sesion.IniciarConexion();
            return Ok(new { mensaje = "Conexión iniciada" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
```

## Subida de archivos XML

```csharp
[HttpPost("parsear")]
public async Task<IActionResult> Parsear(IFormFile file)
{
    if (file == null || file.Length == 0)
        return BadRequest("Archivo no válido");

    var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
    Directory.CreateDirectory(uploadsDir);

    var path = Path.Combine(uploadsDir, file.FileName);
    using (var stream = new FileStream(path, FileMode.Create))
        await file.CopyToAsync(stream);

    var cfdi = LectorCFDI.Leer(path);
    return Ok(cfdi);
}
```

## Estructura wwwroot/

```
wwwroot/
├── index.html
├── pages/           → páginas HTML (sesion, seleccion-xml, resumen)
├── css/app.css      → Tailwind compilado
├── js/              → scripts vanilla JS
│   ├── api.js       → fetch wrapper para endpoints
│   └── page-name.js → lógica de cada página
└── lib/             → librerías externas (Flowbite, Tailwind CDN)
```

## Frontend JS — llamadas API

```javascript
// api.js
const API = {
    async get(url) {
        const res = await fetch(url);
        if (!res.ok) throw await res.json();
        return res.json();
    },
    async post(url, data) {
        const res = await fetch(url, {
            method: 'POST',
            headers: data instanceof FormData ? {} : { 'Content-Type': 'application/json' },
            body: data instanceof FormData ? data : JSON.stringify(data)
        });
        if (!res.ok) throw await res.json();
        return res.json();
    }
};

// Uso: API.get('/api/sesion/status')
// Uso: API.post('/api/sesion/conectar')
```

## Gestión de sesión COM (Singleton en web)

```csharp
// El servicio SDK se registra como singleton porque COM requiere
// mantener la misma sesión a través de requests.
// Solo funciona en Windows.
builder.Services.AddSingleton<SDK_Sesion>();

// En Linux, el servicio debe detectar y lanzar excepción clara.
```

## CORS para red local

```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});
```
