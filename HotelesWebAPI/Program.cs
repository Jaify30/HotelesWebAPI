using HotelesWebAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------------
// ⚙️ CONFIGURACIÓN DE SERVICIOS
// ----------------------------------------------------------

// Controladores + configuración JSON (👈 movido acá)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // acepta PascalCase
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Conexión a SQL Server
builder.Services.AddDbContext<SistemaHotelesContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("CadenaSQL"));
});

// 🔥 CORS (para permitir llamadas desde tu frontend en Vite - localhost:5173)
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins, policy =>
    {
        policy.WithOrigins("http://localhost:5173") // frontend React/Vite
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ----------------------------------------------------------
// 🚀 CONSTRUIR LA APP
// ----------------------------------------------------------
var app = builder.Build();

// ----------------------------------------------------------
// 🌐 CONFIGURACIÓN DEL PIPELINE HTTP
// ----------------------------------------------------------

// Habilitar Swagger SOLO en entorno Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Mostrar página de excepciones detalladas
app.UseDeveloperExceptionPage();

// ----------------------------------------------------------
// 📂 ASEGURAR Y CONFIGURAR WWWROOT
// ----------------------------------------------------------
var webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
if (!Directory.Exists(webRootPath))
{
    Directory.CreateDirectory(webRootPath);
}

// Archivos estáticos (para servir imágenes desde wwwroot)
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(webRootPath),
    RequestPath = ""
});

// ----------------------------------------------------------
// 🚀 CORS + CONTROLADORES
// ----------------------------------------------------------
app.UseCors(MyAllowSpecificOrigins);

// Middleware de autorización (opcional)
app.UseAuthorization();

// Mapea todos los controladores (rutas API)
app.MapControllers();

// Inicia la aplicación
app.Run();
