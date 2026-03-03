using Monolegal.Application.Interfaces;
using Monolegal.Infrastructure.Services;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// 1. CONFIGURACIÓN DE MONGODB DESDE APPSETTINGS
// Lee la cadena "mongodb://localhost:27017" del JSON
var connectionString = builder.Configuration.GetConnectionString("MongoDb");
var mongoClient = new MongoClient(connectionString);
builder.Services.AddSingleton<IMongoClient>(mongoClient);

// 2. REGISTRO DEL SERVICIO
builder.Services.AddScoped<IFacturaService, FacturaService>();

// 3. PERMISOS PARA REACT (CORS)
// Esto es vital para que tu tabla en React no de error de acceso
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>

{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});
var app = builder.Build();

app.UseCors("AllowAll");

// 4. ACTIVAR CORS 
app.UseCors("AllowReactApp");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();