using Microsoft.AspNetCore.SignalR;

namespace SensorRealTimeBackend;

// Heredar de Hub permite que esta clase gestione conexiones WebSocket y envíe mensajes a los clientes conectados.
public class SensorHub : Hub
{
    // Por ahora lo dejamos vacío, ya que el servidor enviará los datos automáticamente,
    // pero aquí podrías poner métodos si el cliente necesitara enviar datos al servidor.
}