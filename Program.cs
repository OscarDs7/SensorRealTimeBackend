using SensorRealTimeBackend; // usamos el namespace del proyecto para acceder a las clases SensorHub y SensorSimulatorWorker

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// 1. Agregar SignalR para habilitar la comunicación en tiempo real entre el servidor y los clientes.
builder.Services.AddSignalR();

// 2. Registrar nuestro simulador de sensor de fondo
builder.Services.AddHostedService<SensorSimulatorWorker>();

// 3. Configurar CORS para permitir que el cliente (que podría estar en otro dominio) se conecte al Hub de SignalR.
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirReact", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173") // Cambia esto al dominio de tu cliente React
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // Permite enviar cookies o credenciales de autenticación si es necesario
                                 // Obligatorio para SignalR/WebSockets
    });
});

var app = builder.Build();

// Usar la política de CORS configurada antes de MapHub para que se apliquen las reglas de CORS a las conexiones de SignalR.
app.UseCors("PermitirReact");

// Mapear el Hub de SignalR para que los clientes puedan conectarse a él.
app.MapHub<SensorHub>("/sensorHub");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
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
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
