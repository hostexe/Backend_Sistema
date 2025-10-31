using backend.Data;
using backend.Mappers;
using backend.Repository;
using backend.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Conexion a la base de datos
builder.Services.AddDbContext<apiDbContext>(options=>
options.UseNpgsql(builder.Configuration.GetConnectionString(name:"conn")));

builder.Services.AddControllers();


//AutoMapper
builder.Services.AddAutoMapper(typeof(cAutoMappers));

//Mapeo de la interfaz del repositorio
builder.Services.AddScoped<iCliente, cClienteRepo>();
builder.Services.AddScoped<iCategoria, cCategoriaRepo>();
builder.Services.AddScoped<iDireccionCliente, cDireccionClienteRepo>();
builder.Services.AddScoped<iProveedor, cProveedorRepo>();
builder.Services.AddScoped<iFormaPago, cFormaPagoRepo>();
builder.Services.AddScoped<iEstado, cEstadoRepo>();
builder.Services.AddScoped<iProducto, cProductoRepo>();
builder.Services.AddScoped<iEntrega, cEntregaRepo>();
builder.Services.AddScoped<iEntregaSeguimiento, cEntregaSeguimientoRepo>();
builder.Services.AddScoped<iRol, cRolRepo>();
builder.Services.AddScoped<iUsuario, cUsuarioRepo>();
builder.Services.AddScoped<iUsuarioCliente, cUsuarioClienteRepo>();
builder.Services.AddScoped<iUsuarioRol, cUsuarioRolRepo>();
builder.Services.AddScoped<iVentaEnc, cVentaEncRepo>();
builder.Services.AddScoped<iVentaDet, cVentaDetRepo>();




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

/*var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();*/

app.MapControllers();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
