using Microsoft.AspNetCore.SignalR;

namespace SensorRealTimeBackend;

public class SensorSimulatorWorker : BackgroundService
{
    private readonly IHubContext<SensorHub> _hubContext;
    private readonly Random _random = new();

    public SensorSimulatorWorker(IHubContext<SensorHub> hubContext)
    {
        _hubContext = hubContext;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Simulación de una Unidad de Energía y Climatización en un Data Center (Enfoque Magutec)
            var telemetriaDataCenter = new
            {
                // ID del sensor o dispositivo
                DeviceId = "UPS_001",

                // Paámetros de la Unidad de Energía y Climatización
                VoltajeEntrada = Math.Round(_random.NextDouble() * (130.0 - 110.0) + 110.0, 1), // Simula variaciones entre 110V y 130V               
                CargaPorcentaje = _random.Next(65, 85), // Porcentaje de capacidad del UPS en uso

                // Parámetros de Climatización del Site
                TemperaturaAmbiente = Math.Round(_random.NextDouble() * (24.0 - 19.0) + 19.0, 1), // Simula variaciones entre 19°C y 24°C (rango ideal en un Site)
                HumedadRelativa = Math.Round(_random.NextDouble() * (55.0 - 40.0) + 40.0, 1), // Simula variaciones entre 40% y 55% de humedad relativa
                
                // Alerta Inteligente Básica
                EstadoBateria = "Normal", // Podría simular estados como "Normal", "Bajo", "Crítico" dependiendo de la carga y el tiempo de uso del UPS
                Timestamp = DateTime.UtcNow // Marca de tiempo para cada lectura
            };  

            // Enviar los datos a todos los clientes conectados al Hub
            await _hubContext.Clients.All.SendAsync("RecibirDatosSensor", telemetriaDataCenter, cancellationToken: stoppingToken);

            // Esperar dos segundos antes de enviar el siguiente dato
            await Task.Delay(2000, stoppingToken);
        }
    }
}