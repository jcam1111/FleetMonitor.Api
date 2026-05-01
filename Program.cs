using FleetMonitor.Api.Data;
using FleetMonitor.Api.Hubs;
using FleetMonitor.Api.Services;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using FleetMonitor.Api.Hubs;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar servicios

// Contexto de Base de Datos SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Servicio de Token
builder.Services.AddScoped<TokenService>();

// Soporte para Controladores y SignalR
builder.Services.AddControllers();
builder.Services.AddSignalR();

// Configuración de Autenticación JWT (con validación estándar)
// NOTA: Se implementa la validación estándar por seguridad. La validación manual no es recomendable.
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),

         // AÑADIR ESTA LÍNEA: Le dice a .NET dónde encontrar el claim del rol.
        RoleClaimType = "role"
    };

    // Configuración para que SignalR pueda recibir el token desde el query string
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/monitoringHub"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS para permitir que el frontend se conecte
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        //policy.WithOrigins("http://localhost:3000") // URL de tu frontend React/NextJS
        policy.WithOrigins("http://localhost:5173") // URL de tu frontend React/NextJS
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("AllowFrontend");

app.UseAuthentication(); // Habilitar autenticación
app.UseAuthorization();  // Habilitar autorización

app.MapControllers();
app.MapHub<MonitoringHub>("/monitoringHub"); // Mapear el Hub de SignalR


// Crear y migrar la base de datos al iniciar
//using (var scope = app.Services.CreateScope())
//{
//    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

//    dbContext.Database.Migrate();
//    // Si la base de datos es relacional (SQLite), forzamos el modo WAL
//    //if (dbContext.Database.IsRelational())
//    //{
//    //    dbContext.Database.ExecuteSqlRaw("PRAGMA journal_mode=WAL;");
//    //}
//    // 2. Luego activas el modo WAL
//    if (dbContext.Database.IsSqlite()) // Es más específico que IsRelational()
//    {
//        dbContext.Database.ExecuteSqlRaw("PRAGMA journal_mode=WAL;");
//    }

//}

// Crear y migrar la base de datos al iniciar
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
}

//var summaries = new[]
//{
//    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
//};

//app.MapGet("/weatherforecast", () =>
//{
//    var forecast =  Enumerable.Range(1, 5).Select(index =>
//        new WeatherForecast
//        (
//            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//            Random.Shared.Next(-20, 55),
//            summaries[Random.Shared.Next(summaries.Length)]
//        ))
//        .ToArray();
//    return forecast;
//})
//.WithName("GetWeatherForecast")
//.WithOpenApi();

app.Run();

//record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
//{
//    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
//}
