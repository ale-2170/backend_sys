using backend_sys.DTOs;
using backend_sys.Interface;
using backend_sys.Models;
using System;

namespace backend_sys.Service
{
    public class ArduinoSimulatorService : BackgroundService
    {

        private readonly ILogger<ArduinoSimulatorService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly Random _random = new();

        public ArduinoSimulatorService(
            ILogger<ArduinoSimulatorService> logger,
            IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var snapshotService = scope.ServiceProvider.GetRequiredService<ISnapshot>();
                    var usuariosService = scope.ServiceProvider.GetRequiredService<IUsuarios>();
                    var emailService = scope.ServiceProvider.GetRequiredService<IServiceEmail>();

                    var temperatura = Math.Round(_random.NextDouble() * 15 + 20, 2);
                    var humedad = Math.Round(_random.NextDouble() * 40 + 40, 2);

                    var fecha = DateTime.UtcNow;

                    var cuerpo = $"""
                     📡 Lectura del sensor IoT
                   
                     🌡 Temperatura: {temperatura} °C
                     💧 Humedad: {humedad} %
                     🕒 Fecha (UTC): {fecha}
                     """;

                    // Guardar snapshot
                    await snapshotService.CreateAsync(new SnapshotDTO
                    {
                        FechaHora = fecha,
                        Temperatura = (decimal)temperatura,
                        HumedadPorcentaje = (decimal)humedad
                    });

                    // Obtener usuarios
                    var usuarios = await usuariosService.GetAllUsers();

                    // Enviar correos en paralelo
                    var tareas = usuarios
                        .Where(u => !string.IsNullOrWhiteSpace(u.Email))
                        .Select(u =>
                            emailService.SentEmail(
                                u.Email!,
                                "Lectura de Sensor IoT",
                                cuerpo
                            )
                        );

                    await Task.WhenAll(tareas);

                    _logger.LogInformation(
                        "Simulación ejecutada correctamente | Temp: {Temp} | Hum: {Hum}",
                        temperatura,
                        humedad
                    );

                    await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    // Apagado limpio
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error en ArduinoSimulatorService");
                }
            }
        }
    }
}

/*(5) (10 )*/