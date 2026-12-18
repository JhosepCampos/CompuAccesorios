namespace CompuAccesorios.Services
{
    public class PedidoVencimientoService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PedidoVencimientoService> _logger;
        private static readonly TimeSpan Intervalo = TimeSpan.FromMinutes(5);

        public PedidoVencimientoService(
            IServiceScopeFactory scopeFactory,
            ILogger<PedidoVencimientoService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(Intervalo);

            await ProcesarVencidosAsync();

            while (!stoppingToken.IsCancellationRequested &&
                   await timer.WaitForNextTickAsync(stoppingToken))
            {
                await ProcesarVencidosAsync();
            }
        }

        private async Task ProcesarVencidosAsync()
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var pedidoService = scope.ServiceProvider.GetRequiredService<IPedidoService>();
                int cancelados = await pedidoService.CancelarPendientesVencidosAsync();

                if (cancelados > 0)
                {
                    _logger.LogInformation("Se cancelaron automáticamente {Cantidad} pedido(s) vencido(s) (>48h).", cancelados);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar la cancelación automática de pedidos vencidos.");
            }
        }
    }
}
