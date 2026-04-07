using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using tarea8.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Base de Datos
builder.Services.AddDbContext<tarea8Context>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("tarea8Context") ?? throw new InvalidOperationException("Connection string 'tarea8Context' not found.")));

// 2. PASO A: CONFIGURAR LA POLÍTICA (Usaremos "PermitirReact" para todo)
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirReact", policy =>
    {
        policy.AllowAnyOrigin()   // Esto permite que entre desde cualquier puerto (5173, 5500, etc.)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 3. PASO B: ACTIVAR LA POLÍTICA (Debe coincidir el nombre exacto)
app.UseCors("PermitirReact");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();